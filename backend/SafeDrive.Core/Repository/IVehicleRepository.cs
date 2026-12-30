using SafeDrive.Core.Entities;
using SafeDrive.Core.Enums;

namespace SafeDrive.Core.Repository
{
    public interface IVehicleRepository
    {
        Task<(IReadOnlyList<Vehicle> Items, int TotalCount)> GetPagedAsync(
            int pageNumber,
            int pageSize,
            string? search,
            VehicleType? type,
            string? sortBy,
            bool sortDescending);

        Task<Vehicle?> GetByIdAsync(int id);
        Task<Vehicle?> GetByIdWithTripsAsync(int id);
        Task<bool> PlateNumberExistsAsync(string plateNumber, int? excludeId = null);
        Task<bool> HasTripsAsync(int vehicleId);
        Task AddAsync(Vehicle vehicle);
        Task UpdateAsync(Vehicle vehicle);
        Task DeleteAsync(Vehicle vehicle);
    }
}