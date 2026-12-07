using System.ComponentModel.DataAnnotations;
using JobTracker.Models;

namespace JobTracker.Dtos;

// STEP 11 - DTOs FOR JOB APPLICATIONS
// CreateApplicationRequest = what the frontend SENDS to add a new job to the tracker.
// Notice there is NO Id and NO UserId:
//   - the database creates the Id
//   - the UserId comes from the login token (the server decides it, never the caller),
//     so nobody can create applications "as" someone else.
public class CreateApplicationRequest
{
    [Required]
    [MaxLength(150)]
    public string CompanyName { get; set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    public string JobTitle { get; set; } = string.Empty;

    [Url(ErrorMessage = "Job link must be a full web address, starting with https://")]
    [MaxLength(500)]
    public string? JobUrl { get; set; }

    [MaxLength(150)]
    public string? Location { get; set; }

    [MaxLength(100)]
    public string? SalaryRange { get; set; }

    // The full job advert text. The AI feature will read this later.
    public string? JobDescription { get; set; }

    public string? Notes { get; set; }

    // Starts in the Wishlist column unless the caller says otherwise.
    public ApplicationStatus Status { get; set; } = ApplicationStatus.Wishlist;

    public DateTime? DateApplied { get; set; }
}