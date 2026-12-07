using JobTracker.Data;
using JobTracker.Dtos;
using JobTracker.Models;
using Microsoft.EntityFrameworkCore;

namespace JobTracker.Services;

// STEP 12 - THE APPLICATIONS SERVICE (the real work)
public class JobApplicationService : IJobApplicationService
{
    private readonly AppDbContext _context;

    public JobApplicationService(AppDbContext context)
    {
        _context = context;
    }

    // READ ALL (with optional filters) ---------------------------------------
    public async Task<List<ApplicationResponse>> GetAllAsync(int userId, ApplicationStatus? status, string? search)
    {
        // Start with ONLY this user's rows. Everything after this narrows it further.
        var query = _context.JobApplications
            .AsNoTracking() // read-only, so skip change-tracking (faster)
            .Where(a => a.UserId == userId);

        // FILTER by status, e.g. only "Interview".
        if (status.HasValue)
        {
            query = query.Where(a => a.Status == status.Value);
        }

        // SEARCH in the company name or job title.
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(a => a.CompanyName.Contains(term) || a.JobTitle.Contains(term));
        }

        // Most recently touched first.
        var items = await query.OrderByDescending(a => a.UpdatedAt).ToListAsync();

        return items.Select(ToResponse).ToList();
    }

    // READ ONE -----------------------------------------------------------------
    public async Task<ApplicationResponse?> GetByIdAsync(int userId, int id)
    {
        // Both conditions matter: the right Id AND the right owner.
        var application = await _context.JobApplications
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == id && a.UserId == userId);

        return application is null ? null : ToResponse(application);
    }

    // CREATE -------------------------------------------------------------------
    public async Task<ApplicationResponse> CreateAsync(int userId, CreateApplicationRequest request)
    {
        var now = DateTime.UtcNow;

        var application = new JobApplication
        {
            UserId = userId, // set by the SERVER from the token, never by the caller
            CompanyName = request.CompanyName.Trim(),
            JobTitle = request.JobTitle.Trim(),
            JobUrl = request.JobUrl,
            Location = request.Location,
            SalaryRange = request.SalaryRange,
            JobDescription = request.JobDescription,
            Notes = request.Notes,
            Status = request.Status,
            // If it is created straight into "Applied" and no date was given, use today.
            DateApplied = request.DateApplied
                ?? (request.Status == ApplicationStatus.Applied ? now : null),
            CreatedAt = now,
            UpdatedAt = now
        };

        _context.JobApplications.Add(application);
        await _context.SaveChangesAsync();

        return ToResponse(application);
    }

    // UPDATE (edit all fields) -----------------------------------------------
    public async Task<bool> UpdateAsync(int userId, int id, UpdateApplicationRequest request)
    {
        // No AsNoTracking here: we WANT EF Core to watch this object for changes.
        var application = await _context.JobApplications
            .FirstOrDefaultAsync(a => a.Id == id && a.UserId == userId);

        if (application is null)
        {
            return false;
        }

        application.CompanyName = request.CompanyName.Trim();
        application.JobTitle = request.JobTitle.Trim();
        application.JobUrl = request.JobUrl;
        application.Location = request.Location;
        application.SalaryRange = request.SalaryRange;
        application.JobDescription = request.JobDescription;
        application.Notes = request.Notes;
        application.Status = request.Status;
        application.DateApplied = request.DateApplied;
        application.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(); // EF Core writes an UPDATE for what changed
        return true;
    }

    // UPDATE STATUS ONLY (drag-and-drop on the board) ---------------------
    public async Task<bool> UpdateStatusAsync(int userId, int id, ApplicationStatus status)
    {
        var application = await _context.JobApplications
            .FirstOrDefaultAsync(a => a.Id == id && a.UserId == userId);

        if (application is null)
        {
            return false;
        }

        application.Status = status;
        application.UpdatedAt = DateTime.UtcNow;

        // Moving a card to "Applied" for the first time records the date automatically.
        if (status == ApplicationStatus.Applied && application.DateApplied is null)
        {
            application.DateApplied = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync();
        return true;
    }

    // DELETE -------------------------------------------------------------------
    public async Task<bool> DeleteAsync(int userId, int id)
    {
        var application = await _context.JobApplications
            .FirstOrDefaultAsync(a => a.Id == id && a.UserId == userId);

        if (application is null)
        {
            return false;
        }

        _context.JobApplications.Remove(application);
        await _context.SaveChangesAsync();
        return true;
    }

    // A small helper that turns a database model into a response DTO.
    // Written once here so every method returns the same shape.
    private static ApplicationResponse ToResponse(JobApplication a) => new()
    {
        Id = a.Id,
        CompanyName = a.CompanyName,
        JobTitle = a.JobTitle,
        JobUrl = a.JobUrl,
        Location = a.Location,
        SalaryRange = a.SalaryRange,
        JobDescription = a.JobDescription,
        Notes = a.Notes,
        Status = a.Status,
        DateApplied = a.DateApplied,
        CreatedAt = a.CreatedAt,
        UpdatedAt = a.UpdatedAt
    };
}