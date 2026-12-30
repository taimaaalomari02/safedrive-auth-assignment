using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SafeDrive.Core.DTOs;
using SafeDrive.Core.Service;

namespace SafeDrive.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(Roles = "Admin,SafetyManager,Driver")]
public class ReportsController(IScorecardService scorecardService) : ControllerBase
{
    // GET /api/Reports/scorecards?from=2026-01-01&to=2026-12-31&driverId=3
    [HttpGet("scorecards")]
    public async Task<ActionResult<List<DriverScorecardRowDto>>> GetScorecards(
        [FromQuery] DateTime from,
        [FromQuery] DateTime to,
        [FromQuery] int? driverId)
    {
        if (to < from)
            return BadRequest("'to' must be on or after 'from'.");

        if (!TryScopeDriverId(driverId, out var scopedDriverId))
            return Forbid();

        return Ok(await scorecardService.GetScorecardsAsync(from, to, scopedDriverId));
    }

    // GET /api/Reports/scorecards/excel?from=2026-01-01&to=2026-12-31&driverId=3
    [HttpGet("scorecards/excel")]
    public async Task<IActionResult> ExportExcel(
        [FromQuery] DateTime from,
        [FromQuery] DateTime to,
        [FromQuery] int? driverId)
    {
        if (to < from)
            return BadRequest("'to' must be on or after 'from'.");

        if (!TryScopeDriverId(driverId, out var scopedDriverId))
            return Forbid();

        var bytes = await scorecardService.ExportExcelAsync(from, to, scopedDriverId);

        return File(
            bytes,
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            $"driver-scorecards_{from:yyyyMMdd}_{to:yyyyMMdd}.xlsx");
    }

    // GET /api/Reports/scorecards/pdf?from=2026-01-01&to=2026-12-31&driverId=3
    [HttpGet("scorecards/pdf")]
    public async Task<IActionResult> ExportPdf(
        [FromQuery] DateTime from,
        [FromQuery] DateTime to,
        [FromQuery] int? driverId)
    {
        if (to < from)
            return BadRequest("'to' must be on or after 'from'.");

        if (!TryScopeDriverId(driverId, out var scopedDriverId))
            return Forbid();

        var bytes = await scorecardService.ExportPdfAsync(from, to, scopedDriverId);

        return File(
            bytes,
            "application/pdf",
            $"driver-scorecards_{from:yyyyMMdd}_{to:yyyyMMdd}.pdf");
    }

    // Admin / SafetyManager: any driver (or all drivers when driverId is empty).
    // Driver: only his own scorecard, taken from the token.
    private bool TryScopeDriverId(int? requestedDriverId, out int? driverId)
    {
        driverId = requestedDriverId;

        if (!User.IsInRole("Driver"))
            return true;

        var value = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(value, out var ownId) || ownId <= 0)
            return false;

        if (requestedDriverId.HasValue && requestedDriverId.Value != ownId)
            return false;

        driverId = ownId;
        return true;
    }
}