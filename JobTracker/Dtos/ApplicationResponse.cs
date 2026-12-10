using JobTracker.Models;

namespace JobTracker.Dtos;

// What the API SENDS BACK for an application.
// It has no UserId on purpose: the caller only ever sees their own data anyway.
public class ApplicationResponse
{
    public int Id { get; set; }
    public string CompanyName { get; set; } = string.Empty;
    public string JobTitle { get; set; } = string.Empty;
    public string? JobUrl { get; set; }
    public string? Location { get; set; }
    public string? SalaryRange { get; set; }
    public string? JobDescription { get; set; }
    public string? Notes { get; set; }
    public ApplicationStatus Status { get; set; }
    public DateTime? DateApplied { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    // NEW: the AI match score (0-100) from the saved analysis.
    // null means "this job has not been analysed yet".
    public int? MatchScore { get; set; }
}