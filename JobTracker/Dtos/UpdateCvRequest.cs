using System.ComponentModel.DataAnnotations;

namespace JobTracker.Dtos;

// What the frontend SENDS to save the CV.
// "string?" (nullable) means an empty value is allowed, so a user can clear their CV.
// MaxLength stops someone pasting a whole novel (20,000 characters is far more than a CV).
public class UpdateCvRequest
{
    [MaxLength(20000, ErrorMessage = "Your CV is too long. The limit is 20,000 characters.")]
    public string? CvText { get; set; }
}