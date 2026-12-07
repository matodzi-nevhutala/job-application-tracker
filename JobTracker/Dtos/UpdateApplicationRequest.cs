using System.ComponentModel.DataAnnotations;
using JobTracker.Models;

namespace JobTracker.Dtos;

// What the frontend SENDS to edit an existing application (PUT).
// The Id comes from the URL (PUT api/Applications/5), not from the body.
public class UpdateApplicationRequest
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

    public string? JobDescription { get; set; }

    public string? Notes { get; set; }

    public ApplicationStatus Status { get; set; } = ApplicationStatus.Wishlist;

    public DateTime? DateApplied { get; set; }
}