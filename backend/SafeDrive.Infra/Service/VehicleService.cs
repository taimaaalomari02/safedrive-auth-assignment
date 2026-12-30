using FluentValidation;
using FluentValidation.Results;
using SafeDrive.Core.DTOs;
using SafeDrive.Core.DTOs.Common;
using SafeDrive.Core.Enums;
using SafeDrive.Core.Exceptions;
using SafeDrive.Core.Mappings;
using SafeDrive.Core.Repository;
using SafeDrive.Core.Service;

namespace SafeDrive.Infra.Service
{
    public class VehicleService(
        IVehicleRepository vehicleRepository,
        IValidator<CreateVehicleDto> createValidator,
        IValidator<UpdateVehicleDto> updateValidator) : IVehicleService
    {
        public async Task<PagedResponseDto<VehicleResponseDto>> GetVehiclesAsync(
            int pageNumber,
            int pageSize,
            string? search,
            VehicleType? type,
            string? sortBy,
            bool sortDescending)
        {
            // Clamp pagination bounds to prevent invalid page numbers or oversized queries
            var safePage = Math.Max(1, pageNumber);
            var safeSize = Math.Clamp(pageSize, 1, 100);

            var (items, totalCount) = await vehicleRepository.GetPagedAsync(
                safePage, safeSize, search, type, sortBy, sortDescending);

            var dtos = items.Select(v => v.ToDto()).ToList();
            var totalPages = (int)Math.Ceiling(totalCount / (double)safeSize);

            return new PagedResponseDto<VehicleResponseDto>(dtos, safePage, safeSize, totalCount, totalPages);
        }

        public async Task<VehicleResponseDto> GetVehicleByIdAsync(int id)
        {
            var vehicle = await vehicleRepository.GetByIdAsync(id)
                ?? throw new KeyNotFoundException($"Vehicle with ID {id} was not found.");

            return vehicle.ToDto();
        }

        public async Task<IReadOnlyList<VehicleTripResponseDto>> GetVehicleTripsAsync(int id)
        {
            var vehicle = await vehicleRepository.GetByIdWithTripsAsync(id)
                ?? throw new KeyNotFoundException($"Vehicle with ID {id} was not found.");

            // Return most recent trips first for vehicle history display
            return vehicle.Trips
                .OrderByDescending(t => t.StartedAt)
                .Select(t => t.ToVehicleTripDto())
                .ToList();
        }

        public async Task<VehicleResponseDto> CreateVehicleAsync(CreateVehicleDto dto)
        {
            await createValidator.ValidateAndThrowAsync(dto);

            var vehicle = dto.ToEntity();

            // Enforce normalized plate uniqueness (maps to 409 Conflict)
            if (await vehicleRepository.PlateNumberExistsAsync(vehicle.PlateNumber))
                throw new AppExceptions.ConflictException($"A vehicle with plate number '{vehicle.PlateNumber}' already exists.");

            await vehicleRepository.AddAsync(vehicle);
            return vehicle.ToDto();
        }

        public async Task<VehicleResponseDto> UpdateVehicleAsync(int id, UpdateVehicleDto dto)
        {
            await updateValidator.ValidateAndThrowAsync(dto);

            var vehicle = await vehicleRepository.GetByIdAsync(id)
                ?? throw new KeyNotFoundException($"Vehicle with ID {id} was not found.");

            // Check plate uniqueness against other vehicles (excluding the current vehicle ID)
            var cleanPlate = dto.PlateNumber.Trim().ToUpperInvariant();
            if (await vehicleRepository.PlateNumberExistsAsync(cleanPlate, excludeId: id))
                throw new AppExceptions.ConflictException($"A vehicle with plate number '{cleanPlate}' already exists.");

            vehicle.ApplyUpdate(dto);

            await vehicleRepository.UpdateAsync(vehicle);
            return vehicle.ToDto();
        }

        public async Task DeleteVehicleAsync(int id)
        {
            var vehicle = await vehicleRepository.GetByIdAsync(id)
                ?? throw new KeyNotFoundException($"Vehicle with ID {id} was not found.");

            // Prevent deleting vehicles with recorded trips to preserve historical trip integrity (400 Bad Request)
            if (await vehicleRepository.HasTripsAsync(id))
            {
                throw new ValidationException([
                    new ValidationFailure(nameof(id), "Cannot delete a vehicle that has recorded trips.")
                ]);
            }

            await vehicleRepository.DeleteAsync(vehicle);
        }
    }
}