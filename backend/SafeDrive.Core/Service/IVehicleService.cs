using SafeDrive.Core.DTOs;
using SafeDrive.Core.DTOs.Common;
using SafeDrive.Core.Enums;

namespace SafeDrive.Core.Service
{
    public interface IVehicleService
    {
        Task<PagedResponseDto<VehicleResponseDto>> GetVehiclesAsync(
            int pageNumber,
            int pageSize,
            string? search,
            VehicleType? type,
            string? sortBy,
            bool sortDescending);

        Task<VehicleResponseDto> GetVehicleByIdAsync(int id);
        Task<IReadOnlyList<VehicleTripResponseDto>> GetVehicleTripsAsync(int id);
        Task<VehicleResponseDto> CreateVehicleAsync(CreateVehicleDto dto);
        Task<VehicleResponseDto> UpdateVehicleAsync(int id, UpdateVehicleDto dto);
        Task DeleteVehicleAsync(int id);
    }
}