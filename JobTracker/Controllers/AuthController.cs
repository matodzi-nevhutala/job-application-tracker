using System.Security.Claims;
using JobTracker.Data;
using JobTracker.Dtos;
using JobTracker.Models;
using JobTracker.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JobTracker.Controllers;

// STEP 9 - THE AUTH CONTROLLER
// Handles creating accounts and logging in.
[Route("api/[controller]")] // -> api/Auth
[ApiController]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ITokenService _tokenService;

    // Dependency injection: ASP.NET Core creates these and hands them to us.
    public AuthController(AppDbContext context, ITokenService tokenService)
    {
        _context = context;
        _tokenService = tokenService;
    }

    // POST api/Auth/register
    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> Register(RegisterRequest request)
    {
        // Emails are stored in lowercase so "Me@Mail.com" and "me@mail.com" are the same person.
        var email = request.Email.Trim().ToLowerInvariant();

        // Is this email already taken? AnyAsync asks the database "does at least one row match?"
        var emailTaken = await _context.Users.AnyAsync(u => u.Email == email);
        if (emailTaken)
        {
            return Conflict("An account with this email already exists."); // 409
        }

        var user = new User
        {
            FullName = request.FullName.Trim(),
            Email = email,
            // BCrypt turns the password into a one-way hash (with a random "salt" built in).
            // We store ONLY the hash, never the password itself.
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password)
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync(); // the database gives the user their Id here

        return Ok(BuildResponse(user)); // registering also logs you in
    }

    // POST api/Auth/login
    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login(LoginRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);

        // BCrypt.Verify checks the typed password against the stored hash.
        // We give the SAME message for "no such email" and "wrong password",
        // so an attacker can't use the API to find out which emails have accounts.
        if (user is null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
        {
            return Unauthorized("Invalid email or password."); // 401
        }

        return Ok(BuildResponse(user));
    }

    // GET api/Auth/me
    // [Authorize] = "you must send a valid token to use this endpoint".
    // This is a quick way to PROVE that your login token works.
    [Authorize]
    [HttpGet("me")]
    public ActionResult GetCurrentUser()
    {
        // "User" here is the person making the request, rebuilt from their token's claims.
        return Ok(new
        {
            Id = User.FindFirstValue(ClaimTypes.NameIdentifier),
            Email = User.FindFirstValue(ClaimTypes.Email),
            FullName = User.FindFirstValue(ClaimTypes.Name)
        });
    }

    // A small helper so register and login build their response the same way.
    private AuthResponse BuildResponse(User user)
    {
        var (token, expiresAt) = _tokenService.CreateToken(user);
        return new AuthResponse
        {
            Token = token,
            ExpiresAt = expiresAt,
            FullName = user.FullName,
            Email = user.Email
        };
    }
}