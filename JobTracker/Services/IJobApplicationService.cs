using JobTracker.Dtos;
using JobTracker.Models;

namespace JobTracker.Services;

// STEP 12 - THE APPLICATIONS SERVICE (contract)
// Every method takes a userId. That is the KEY SECURITY IDEA of this whole app:
// each query is limited to ONE user's rows, so nobody can see or change another user's data.
public interface IJobApplicationService
{
    // List this user's applications. "status" and "search" are optional filters.
    Task<List<ApplicationResponse>> GetAllAsync(int userId, ApplicationStatus? status, string? search);

    // One application, or null if it doesn't exist OR belongs to someone else.
    Task<ApplicationResponse?> GetByIdAsync(int userId, int id);

    Task<ApplicationResponse> CreateAsync(int userId, CreateApplicationRequest request);

    // true = updated, false = not found (or not yours)
    Task<bool> UpdateAsync(int userId, int id, UpdateApplicationRequest request);

    // Used when a card is dragged to another column.
    Task<bool> UpdateStatusAsync(int userId, int id, ApplicationStatus status);

    Task<bool> DeleteAsync(int userId, int id);
}