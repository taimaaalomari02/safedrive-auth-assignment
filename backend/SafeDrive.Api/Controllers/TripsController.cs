using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SafeDrive.Core.DTOs;
using SafeDrive.Core.Service;
using System.Security.Claims;
using SafeDrive.Core.DTOs.Common;
namespace SafeDrive.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TripsController(
        ITripService tripService) : ControllerBase
    {
        [HttpPost("start")]
        // [Authorize(Roles = "Driver")]
        [Authorize]
        [Authorize(Roles = "Driver")]
        public async Task<ActionResult<TripResponseDto>> StartTrip(
            [FromBody] StartTripDto dto)
        {
            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!int.TryParse(userId, out int driverId) || driverId <= 0)
                return Unauthorized();

            var createdTrip =
                await tripService.StartTripAsync(driverId, dto);

            return StatusCode(
                StatusCodes.Status201Created, createdTrip);
        }

        [HttpPost("{tripId:int}/end")]
        [Authorize]
        [Authorize(Roles = "Driver")]
        public async Task<ActionResult<TripResponseDto>> EndTrip(
    int tripId,
    [FromBody] EndTripDto dto)
        {
            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!int.TryParse(userId, out int driverId)
                || driverId <= 0)
                return Unauthorized();

            var completedTrip = await tripService.EndTripAsync(
                driverId,
                tripId,
                dto);

            return Ok(completedTrip);

        }
        [HttpGet]
        [Authorize]
        [Authorize(Roles = "Admin,SafetyManager,Driver")]
        public async Task<ActionResult<
    PagedResponseDto<TripResponseDto>>> GetAll(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] int? driverId = null,
        [FromQuery] int? vehicleId = null,
        [FromQuery] DateOnly? fromDate = null,
        [FromQuery] DateOnly? toDate = null,
        [FromQuery] decimal? minScore = null,
        [FromQuery] decimal? maxScore = null,
        [FromQuery] string? sortBy = null,
        [FromQuery] bool sortDescending = true)
        {
            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!int.TryParse(userId, out int currentUserId)
                || currentUserId <= 0)
                return Unauthorized();

            if (User.IsInRole("Driver"))
            {
                if (driverId.HasValue &&
                    driverId.Value != currentUserId)
                    return Forbid();

                driverId = currentUserId;
            }

            var result = await tripService.GetTripsAsync(
                pageNumber,
                pageSize,
                driverId,
                vehicleId,
                fromDate,
                toDate,
                minScore,
                maxScore,
                sortBy,
                sortDescending);

            return Ok(result);
        }
        [HttpGet("{tripId:int}")]
        [Authorize]
        [Authorize(Roles = "Admin,SafetyManager,Driver")]
        public async Task<ActionResult<TripDetailsResponseDto>>
    GetTripDetails(int tripId)
        {
            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!int.TryParse(userId, out int currentUserId)
                || currentUserId <= 0)
                return Unauthorized();

            int? driverId = null;

            if (User.IsInRole("Driver"))
                driverId = currentUserId;

            var result = await tripService
                .GetTripDetailsAsync(tripId, driverId);

            return Ok(result);
        }
    }
}