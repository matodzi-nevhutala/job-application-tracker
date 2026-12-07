using System.ComponentModel.DataAnnotations;

namespace JobTracker.Dtos;

// What the caller SENDS to log in.
public class LoginRequest
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}