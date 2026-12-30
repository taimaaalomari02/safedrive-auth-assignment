using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SafeDrive.Core.DTOs;
using SafeDrive.Core.Service;

namespace SafeDrive.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DashboardController(IDashboardService dashboardService) : ControllerBase
{
    [HttpGet("kpis")]
    [Authorize(Roles = "Admin,SafetyManager")]
    public async Task<ActionResult<KpiCardsDto>> GetKpis() =>
        Ok(await dashboardService.GetKpiCardsAsync());

    [HttpGet("charts/weekly-scores")]
    [Authorize(Roles = "Admin,SafetyManager")]
    public async Task<ActionResult<IReadOnlyList<WeeklyScorePointDto>>> GetWeeklyFleetScores() =>
        Ok(await dashboardService.GetWeeklyFleetScoresAsync());

    [HttpGet("charts/events-by-type")]
    [Authorize(Roles = "Admin,SafetyManager")]
    public async Task<ActionResult<IReadOnlyList<EventTypeCountDto>>> GetFleetEventsByType() =>
        Ok(await dashboardService.GetFleetEventsByTypeAsync());

    [HttpGet("driver")]
    [Authorize(Roles = "Driver")]
    public async Task<ActionResult<DriverScorecardDto>> GetDriverScorecard()
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdClaim, out var driverId) || driverId <= 0)
            return Unauthorized();

        return Ok(await dashboardService.GetDriverScorecardAsync(driverId));
    }
}
