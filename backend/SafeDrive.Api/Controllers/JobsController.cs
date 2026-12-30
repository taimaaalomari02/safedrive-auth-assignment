using Hangfire;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SafeDrive.Infra.Jobs;

namespace SafeDrive.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class JobsController(IBackgroundJobClient backgroundJobs) : ControllerBase
{
    [HttpPost("nightly-scoring")]
    public IActionResult TriggerNightlyScoring()
    {
        var jobId = backgroundJobs.Enqueue<NightlyScoringJob>(job => job.ExecuteAsync());
        return Accepted(new { jobId, message = "Nightly driver scoring job enqueued." });
    }
    [HttpPost("weekly-scorecard")]
    public IActionResult TriggerWeeklyScorecard()
    {
        var jobId = backgroundJobs.Enqueue<WeeklyScorecardJob>(job => job.ExecuteAsync());
        return Accepted(new { jobId, message = "Weekly driver scorecard email job enqueued." });
    }

}
