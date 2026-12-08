using JobTracker.Dtos;

namespace JobTracker.Services;

// THE PROFILE SERVICE (contract)
// Handles the user's own profile data. For now that is just the master CV.
public interface IProfileService
{
    Task<CvResponse> GetCvAsync(int userId);

    // true = saved, false = user not found
    Task<bool> SaveCvAsync(int userId, string? cvText);
}