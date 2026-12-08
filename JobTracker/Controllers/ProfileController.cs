using System.Security.Claims;
using JobTracker.Dtos;
using JobTracker.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JobTracker.Controllers;

// THE PROFILE CONTROLLER
// [Authorize] = every endpoint here needs a valid login token.
[Authorize]
[Route("api/[controller]")] // -> api/Profile
[ApiController]
public class ProfileController : ControllerBase
{
    private readonly IProfileService _service;

    public ProfileController(IProfileService service)
    {
        _service = service;
    }

    // The logged-in user's Id, read from their token (same trick as ApplicationsController).
    private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    // GET api/Profile/cv
    [HttpGet("cv")]
    public async Task<ActionResult<CvResponse>> GetCv()
    {
        var cv = await _service.GetCvAsync(CurrentUserId);
        return Ok(cv);
    }

    // PUT api/Profile/cv
    [HttpPut("cv")]
    public async Task<ActionResult> SaveCv(UpdateCvRequest request)
    {
        var saved = await _service.SaveCvAsync(CurrentUserId, request.CvText);
        return saved ? NoContent() : NotFound("User not found.");
    }
}