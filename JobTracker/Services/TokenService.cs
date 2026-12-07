using System.Security.Claims;
using System.Text;
using JobTracker.Models;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace JobTracker.Services;

// STEP 8 - THE TOKEN SERVICE (the real work)
// Creates the JWT. A JWT has three parts:
//   1. a header (which algorithm signed it)
//   2. a payload of CLAIMS (facts about the user: id, email, name, expiry)
//   3. a signature made with our secret key
// Anyone can READ a JWT, but nobody can CHANGE it without the secret key,
// because the signature would no longer match. So the server can trust it.
public class TokenService : ITokenService
{
    private readonly IConfiguration _config;

    // IConfiguration gives us access to appsettings.json AND your user-secrets.
    public TokenService(IConfiguration config)
    {
        _config = config;
    }

    public (string Token, DateTime ExpiresAt) CreateToken(User user)
    {
        // The secret key comes from user-secrets (never from GitHub).
        // It must be at least 32 characters for the HmacSha256 algorithm.
        var secret = _config["Jwt:Key"]
            ?? throw new InvalidOperationException("Jwt:Key is missing. Set it with dotnet user-secrets.");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));

        var expiryMinutes = int.Parse(_config["Jwt:ExpiryMinutes"] ?? "60");
        var expiresAt = DateTime.UtcNow.AddMinutes(expiryMinutes);

        var descriptor = new SecurityTokenDescriptor
        {
            // CLAIMS: the facts stored inside the token.
            // NameIdentifier = the user's Id. We use it later to find "my applications".
            Subject = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Name, user.FullName)
            }),
            Expires = expiresAt,
            Issuer = _config["Jwt:Issuer"],     // who created the token
            Audience = _config["Jwt:Audience"], // who the token is meant for
            SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
        };

        var token = new JsonWebTokenHandler().CreateToken(descriptor);
        return (token, expiresAt);
    }
}