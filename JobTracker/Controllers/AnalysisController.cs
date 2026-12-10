using System.Security.Claims;
using JobTracker.Dtos;
using JobTracker.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace JobTracker.Controllers;

// THE ANALYSIS CONTROLLER (updated: running an analysis is now rate limited)
// Addresses look like:  api/applications/5/analysis
[Authorize]
[Route("api/applications/{applicationId:int}/analysis")]
[ApiController]
public class AnalysisController : ControllerBase
{
    private readonly IAnalysisService _service;

    public AnalysisController(IAnalysisService service)
    {
        _service = service;
    }

    private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    // GET api/applications/5/analysis -> the saved analysis (404 if there isn't one yet)
    [HttpGet]
    public async Task<ActionResult<AnalysisResponse>> GetAnalysis(int applicationId, CancellationToken cancellationToken)
    {
        var analysis = await _service.GetAsync(CurrentUserId, applicationId, cancellationToken);

        return analysis is null
            ? NotFound("No analysis yet for this application.")
            : Ok(analysis);
    }

    // POST api/applications/5/analysis -> run a new analysis
    // [EnableRateLimiting("ai")] applies the "ai" limit set up in Program.cs.
    // Reading the saved result (GET) is free, because it costs nothing to the AI service.
    [HttpPost]
    [EnableRateLimiting("ai")]
    public async Task<ActionResult<AnalysisResponse>> RunAnalysis(int applicationId, CancellationToken cancellationToken)
    {
        var outcome = await _service.RunAsync(CurrentUserId, applicationId, cancellationToken);

        // Turn the service's label into the right HTTP answer.
        switch (outcome.Status)
        {
            case AnalysisStatus.Ok:
                return Ok(outcome.Response);
            case AnalysisStatus.NotFound:
                return NotFound("Application not found.");
            case AnalysisStatus.MissingCv:
                return BadRequest("Save your CV on the My CV page first.");
            case AnalysisStatus.MissingJobDescription:
                return BadRequest("Paste the job description into this application first.");
            default:
                return Problem("The analysis could not be completed.");
        }
    }
}