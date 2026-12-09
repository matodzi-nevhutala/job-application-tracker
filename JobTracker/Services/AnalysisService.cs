using System.Text.Json;
using JobTracker.Data;
using JobTracker.Dtos;
using JobTracker.Models;
using Microsoft.EntityFrameworkCore;

namespace JobTracker.Services;

// STEP 18 - THE ANALYSIS SERVICE (the real work)
public class AnalysisService : IAnalysisService
{
    private readonly AppDbContext _context;
    private readonly IAiService _ai;

    // We ask for the IAiService INTERFACE. Right now ASP.NET Core gives us the FakeAiService.
    public AnalysisService(AppDbContext context, IAiService ai)
    {
        _context = context;
        _ai = ai;
    }

    // READ the saved analysis ---------------------------------------------------
    public async Task<AnalysisResponse?> GetAsync(int userId, int applicationId, CancellationToken cancellationToken)
    {
        // Both conditions matter: the right application AND it belongs to this user.
        var analysis = await _context.ApplicationAnalyses
            .AsNoTracking()
            .Where(a => a.JobApplicationId == applicationId && a.JobApplication!.UserId == userId)
            .FirstOrDefaultAsync(cancellationToken);

        return analysis is null ? null : ToResponse(analysis, ReadResult(analysis));
    }

    // RUN a new analysis ----------------------------------------------------------
    public async Task<AnalysisOutcome> RunAsync(int userId, int applicationId, CancellationToken cancellationToken)
    {
        // 1. Find the application, but only if it belongs to this user.
        var application = await _context.JobApplications
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == applicationId && a.UserId == userId, cancellationToken);

        if (application is null)
        {
            return new AnalysisOutcome { Status = AnalysisStatus.NotFound };
        }

        // 2. Load the user's name and CV (only those two columns).
        var user = await _context.Users
            .AsNoTracking()
            .Where(u => u.Id == userId)
            .Select(u => new { u.FullName, u.MasterCvText })
            .FirstAsync(cancellationToken);

        // 3. We need BOTH a CV and a job ad to compare.
        if (string.IsNullOrWhiteSpace(user.MasterCvText))
        {
            return new AnalysisOutcome { Status = AnalysisStatus.MissingCv };
        }

        if (string.IsNullOrWhiteSpace(application.JobDescription))
        {
            return new AnalysisOutcome { Status = AnalysisStatus.MissingJobDescription };
        }

        // 4. Ask the AI.
        var output = await _ai.AnalyseAsync(
            user.FullName,
            user.MasterCvText,
            application.JobTitle,
            application.CompanyName,
            application.JobDescription,
            cancellationToken);

        // 5. NEVER trust the AI's answer as it is. Check it first.
        var result = AnalysisValidator.Sanitise(output.Result, user.MasterCvText);

        // 6. Save it, replacing the old analysis if there is one.
        var saved = await _context.ApplicationAnalyses
            .FirstOrDefaultAsync(a => a.JobApplicationId == applicationId, cancellationToken);

        if (saved is null)
        {
            saved = new ApplicationAnalysis { JobApplicationId = applicationId };
            _context.ApplicationAnalyses.Add(saved);
        }

        saved.MatchScore = result.MatchScore;
        saved.ResultJson = JsonSerializer.Serialize(result);
        saved.Provider = output.Provider;
        saved.InputTokens = output.InputTokens;
        saved.OutputTokens = output.OutputTokens;
        saved.CreatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        return new AnalysisOutcome
        {
            Status = AnalysisStatus.Ok,
            Response = ToResponse(saved, result)
        };
    }

    // The result is stored as JSON text, so turn it back into an object.
    private static AnalysisResult ReadResult(ApplicationAnalysis analysis) =>
        JsonSerializer.Deserialize<AnalysisResult>(analysis.ResultJson) ?? new AnalysisResult();

    private static AnalysisResponse ToResponse(ApplicationAnalysis analysis, AnalysisResult result) => new()
    {
        ApplicationId = analysis.JobApplicationId,
        Result = result,
        Provider = analysis.Provider,
        CreatedAt = analysis.CreatedAt
    };
}