using JobTracker.Data;
using JobTracker.Dtos;
using Microsoft.EntityFrameworkCore;

namespace JobTracker.Services;

// THE PROFILE SERVICE (the real work)
public class ProfileService : IProfileService
{
    private readonly AppDbContext _context;

    public ProfileService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<CvResponse> GetCvAsync(int userId)
    {
        // Select(...) fetches ONLY the CV column, not the whole user row (including the password hash).
        var cvText = await _context.Users
            .AsNoTracking()
            .Where(u => u.Id == userId)
            .Select(u => u.MasterCvText)
            .FirstOrDefaultAsync();

        return new CvResponse { CvText = cvText };
    }

    public async Task<bool> SaveCvAsync(int userId, string? cvText)
    {
        var user = await _context.Users.FindAsync(userId);
        if (user is null)
        {
            return false;
        }

        // Empty or whitespace-only text means "no CV", so we store null instead.
        user.MasterCvText = string.IsNullOrWhiteSpace(cvText) ? null : cvText.Trim();

        await _context.SaveChangesAsync();
        return true;
    }
}