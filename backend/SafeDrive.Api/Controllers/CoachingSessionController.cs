using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SafeDrive.Core.DTOs;
using SafeDrive.Core.DTOs.Common;
using SafeDrive.Core.Entities;
using SafeDrive.Core.Enums;
using SafeDrive.Core.Service;
using System.Security.Claims;

namespace SafeDrive.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CoachingSessionsController(ICoachingSessionService coachingSessionService) : ControllerBase
    {
        [HttpPost]
        [Authorize(Roles = "SafetyManager,Admin")]
        public async Task<ActionResult<CoachingSessionResponseDto>> Schedule([FromBody] CreateCoachingSessionDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userId, out int managerId) || managerId <= 0)
                return Unauthorized();

            var created = await coachingSessionService.ScheduleAsync(managerId, dto);
            return StatusCode(StatusCodes.Status201Created, created);
        }

        [HttpPut("{id:int}/reschedule")]
        [Authorize(Roles = "SafetyManager,Admin")]
        public async Task<ActionResult<CoachingSessionResponseDto>> Reschedule(
            int id,
            [FromBody] RescheduleCoachingSessionDto dto)
        {
            var updated = await coachingSessionService.RescheduleAsync(id, dto);
            return Ok(updated);
        }

        [HttpPut("{id:int}/complete")]
        [Authorize(Roles = "SafetyManager,Admin")]
        public async Task<ActionResult<CoachingSessionResponseDto>> Complete(
            int id,
            [FromBody] CompleteCoachingSessionDto dto)
        {
            var updated = await coachingSessionService.CompleteAsync(id, dto);
            return Ok(updated);
        }

        [HttpPut("{id:int}/miss")]
        [Authorize(Roles = "SafetyManager,Admin")]
        public async Task<ActionResult<CoachingSessionResponseDto>> MarkMissed(int id)
        {
            var updated = await coachingSessionService.MarkMissedAsync(id);
            return Ok(updated);
        }

        [HttpGet]
        [Authorize(Roles = "SafetyManager,Admin,Driver")]
        public async Task<ActionResult<PagedResponseDto<CoachingSessionResponseDto>>> GetAll(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] int? driverId = null,
            [FromQuery] CoachingSessionStatus? status = null)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;

            if (!int.TryParse(userId, out int requesterId) || requesterId <= 0)
                return Unauthorized();

            var result = await coachingSessionService.GetAllAsync(pageNumber, pageSize, requesterId, role, driverId, status);
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        [Authorize(Roles = "SafetyManager,Admin,Driver")]
        public async Task<ActionResult<CoachingSessionResponseDto>> GetById(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;

            if (!int.TryParse(userId, out int requesterId) || requesterId <= 0)
                return Unauthorized();

            var session = await coachingSessionService.GetByIdAsync(id, requesterId, role);
            return Ok(session);
        }
    }
}
