using JobTracker.Dtos;

namespace JobTracker.Services;

// STEP 18 - THE ANALYSIS SERVICE (contract)
// Coordinates the whole job: load the CV and job ad, call the AI, check the answer, save it.
public interface IAnalysisService
{
    // The saved analysis for one application, or null if none exists yet.
    Task<AnalysisResponse?> GetAsync(int userId, int applicationId, CancellationToken cancellationToken);

    // Run a fresh analysis and save it (replacing any earlier one).
    Task<AnalysisOutcome> RunAsync(int userId, int applicationId, CancellationToken cancellationToken);
}