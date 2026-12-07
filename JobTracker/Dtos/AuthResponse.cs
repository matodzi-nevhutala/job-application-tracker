namespace JobTracker.Dtos;

// What the API SENDS BACK after a successful register or login.
// Notice: no password, no hash. The frontend keeps the Token and sends it
// with every later request to prove who it is.
public class AuthResponse
{
    // The JWT (JSON Web Token): a signed string that says "this is user #5".
    public string Token { get; set; } = string.Empty;

    // When the token stops working (the user must log in again after this).
    public DateTime ExpiresAt { get; set; }

    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}