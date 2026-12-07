using System.ComponentModel.DataAnnotations;

namespace JobTracker.Dtos;

// STEP 7 - DTOs FOR LOGIN AND REGISTRATION
// A DTO (Data Transfer Object) describes the shape of the JSON that comes IN or goes OUT.
// We use DTOs instead of the User model so a caller can never send things like
// "PasswordHash" or "Id" themselves.

// What the caller SENDS to create an account.
// The [Required], [EmailAddress], [MinLength] rules are checked automatically
// because the controller has [ApiController]. Bad data = automatic "400 Bad Request".
public class RegisterRequest
{
    [Required]
    [MaxLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [MaxLength(256)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MinLength(8, ErrorMessage = "Password must be at least 8 characters.")]
    [MaxLength(100)]
    public string Password { get; set; } = string.Empty;
}