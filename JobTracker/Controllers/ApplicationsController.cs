using System.Security.Claims;
using JobTracker.Dtos;
using JobTracker.Models;
using JobTracker.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JobTracker.Controllers;

// STEP 13 - THE APPLICATIONS CONTROLLER
// [Authorize] on the whole class = EVERY endpoint here needs a valid login token.
// No token (or a bad one) = automatic 401, and our code never even runs.
[Authorize]
[Route("api/[controller]")] // -> api/Applications
[ApiController]
public class ApplicationsController : ControllerBase
{
    private readonly IJobApplicationService _service;

    public ApplicationsController(IJobApplicationService service)
    {
        _service = service;
    }

    // Reads the user's Id out of their token (the "NameIdentifier" claim we put there at login).
    // Every endpoint below uses this to say WHOSE data to touch.
    private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    // GET api/Applications
    // Optional filters:  ?status=Interview   ?search=google   (or both)
    [HttpGet]
    public async Task<ActionResult<List<ApplicationResponse>>> GetApplications(
        [FromQuery] ApplicationStatus? status,
        [FromQuery] string? search)
    {
        var applications = await _service.GetAllAsync(CurrentUserId, status, search);
        return Ok(applications);
    }

    // GET api/Applications/5
    [HttpGet("{id}")]
    public async Task<ActionResult<ApplicationResponse>> GetApplication(int id)
    {
        var application = await _service.GetByIdAsync(CurrentUserId, id);

        // Someone else's application gives the SAME answer as one that doesn't exist (404),
        // so nobody can discover which Ids exist for other users.
        return application is null
            ? NotFound("Application not found.")
            : Ok(application);
    }

    // POST api/Applications
    [HttpPost]
    public async Task<ActionResult<ApplicationResponse>> CreateApplication(CreateApplicationRequest request)
    {
        var created = await _service.CreateAsync(CurrentUserId, request);

        // 201 Created, plus a link to GET the new application.
        return CreatedAtAction(nameof(GetApplication), new { id = created.Id }, created);
    }

    // PUT api/Applications/5  (edit everything)
    [HttpPut("{id}")]
    public async Task<ActionResult> UpdateApplication(int id, UpdateApplicationRequest request)
    {
        var updated = await _service.UpdateAsync(CurrentUserId, id, request);

        return updated ? NoContent() : NotFound("Application not found.");
    }

    // PATCH api/Applications/5/status  (move a card to another column)
    [HttpPatch("{id}/status")]
    public async Task<ActionResult> UpdateStatus(int id, UpdateStatusRequest request)
    {
        var updated = await _service.UpdateStatusAsync(CurrentUserId, id, request.Status!.Value);

        return updated ? NoContent() : NotFound("Application not found.");
    }

    // DELETE api/Applications/5
    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteApplication(int id)
    {
        var deleted = await _service.DeleteAsync(CurrentUserId, id);

        return deleted ? NoContent() : NotFound("Application not found.");
    }
}