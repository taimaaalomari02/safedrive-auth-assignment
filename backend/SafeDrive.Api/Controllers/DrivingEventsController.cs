using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SafeDrive.Core.DTOs;
using SafeDrive.Core.Service;
using System.Security.Claims;

namespace SafeDrive.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DrivingEventsController(
        IDrivingEventService drivingEventService)
        : ControllerBase
    {
        [HttpPost]
        [Authorize]
        [Authorize(Roles = "Driver")]
        public async Task<ActionResult<DrivingEventResponseDto>> Create(
            [FromBody] CreateDrivingEventDto dto)
        {
            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!int.TryParse(userId, out int driverId) ||
                driverId <= 0)
                return Unauthorized();

            var createdEvent = await drivingEventService
                .CreateAsync(driverId, dto);

            return StatusCode(
                StatusCodes.Status201Created, createdEvent);
        }
        [HttpPut("{eventId:int}/dispute")]
        [Authorize]
        [Authorize(Roles = "Driver")]
        public async Task<ActionResult<DrivingEventResponseDto>>
    Dispute(
        int eventId,
        [FromBody] DisputeDrivingEventDto dto)
        {
            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!int.TryParse(userId, out int driverId)
                || driverId <= 0)
                return Unauthorized();

            var result = await drivingEventService.DisputeAsync(
                driverId,
                eventId,
                dto);

            return Ok(result);
        }
        [HttpPut("{eventId:int}/review")]
        [Authorize]
        [Authorize(Roles = "Admin,SafetyManager")]
        public async Task<ActionResult<DrivingEventResponseDto>>
    Review(int eventId)
        {
            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!int.TryParse(userId, out int reviewerId)
                || reviewerId <= 0)
                return Unauthorized();

            var result = await drivingEventService
                .ReviewAsync(eventId, reviewerId);

            return Ok(result);
        }
        [HttpPut("{eventId:int}/accept")]
        [Authorize]
        [Authorize(Roles = "Admin,SafetyManager")]
        public async Task<ActionResult<DrivingEventResponseDto>>
    Accept(int eventId)
        {
            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!int.TryParse(userId, out int reviewerId)
                || reviewerId <= 0)
                return Unauthorized();

            var result = await drivingEventService
                .AcceptAsync(eventId, reviewerId);

            return Ok(result);
        }
        [HttpPut("{eventId:int}/dismiss")]
        [Authorize]
        [Authorize(Roles = "Admin,SafetyManager")]
        public async Task<ActionResult<DrivingEventResponseDto>>
    Dismiss(
        int eventId,
        [FromBody] DismissDrivingEventDto dto)
        {
            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!int.TryParse(userId, out int reviewerId)
                || reviewerId <= 0)
                return Unauthorized();

            var result = await drivingEventService
                .DismissAsync(eventId, reviewerId, dto);

            return Ok(result);
        }
    }
}