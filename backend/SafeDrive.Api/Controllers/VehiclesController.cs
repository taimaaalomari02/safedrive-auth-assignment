using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SafeDrive.Core.DTOs;
using SafeDrive.Core.DTOs.Common;
using SafeDrive.Core.Enums;
using SafeDrive.Core.Service;
using SafeDrive.Core.Storage;

namespace SafeDrive.Api.Controllers
{
    // Authenticated users (Admin, SafetyManager, Driver) can view/search vehicles;
    // only Admins can create, update, or delete vehicles.
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class VehiclesController(IVehicleService vehicleService, IImageService imageService) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<PagedResponseDto<VehicleResponseDto>>> GetAll(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? search = null,
            [FromQuery] VehicleType? type = null,
            [FromQuery] string? sortBy = null,
            [FromQuery] bool sortDescending = false)
        {
            var result = await vehicleService.GetVehiclesAsync(
                pageNumber, pageSize, search, type, sortBy, sortDescending);

            return Ok(result);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<VehicleResponseDto>> GetById(int id)
        {
            var vehicle = await vehicleService.GetVehicleByIdAsync(id);
            return Ok(vehicle);
        }

        [HttpGet("{id:int}/trips")]
        public async Task<ActionResult<IReadOnlyList<VehicleTripResponseDto>>> GetTrips(int id)
        {
            var trips = await vehicleService.GetVehicleTripsAsync(id);
            return Ok(trips);
        }

        [HttpPost("upload-image")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> UploadImage(IFormFile file)
        {
            await using var stream = file.OpenReadStream();
            var url = await imageService.SaveVehicleImageAsync(stream, file.FileName, file.Length);
            return Ok(new { imageUrl = url });
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<VehicleResponseDto>> Create(CreateVehicleDto dto)
        {
            var created = await vehicleService.CreateVehicleAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<VehicleResponseDto>> Update(int id, UpdateVehicleDto dto)
        {
            var existing = await vehicleService.GetVehicleByIdAsync(id);
            var updated = await vehicleService.UpdateVehicleAsync(id, dto);

            // Clean up the replaced local file if PhotoUrl changed
            if (!string.Equals(existing.PhotoUrl, updated.PhotoUrl, StringComparison.OrdinalIgnoreCase))
            {
                imageService.DeleteImage(existing.PhotoUrl);
            }

            return Ok(updated);
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var existing = await vehicleService.GetVehicleByIdAsync(id);
            await vehicleService.DeleteVehicleAsync(id);
            imageService.DeleteImage(existing.PhotoUrl);

            return NoContent();
        }
    }
}