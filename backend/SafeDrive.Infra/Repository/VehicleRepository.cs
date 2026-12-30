using Microsoft.EntityFrameworkCore;
using SafeDrive.Core.Entities;
using SafeDrive.Core.Enums;
using SafeDrive.Core.Repository;
using SafeDrive.Infra.Data;

namespace SafeDrive.Infra.Repository
{
    public class VehicleRepository(AppDbContext db) : IVehicleRepository
    {
        public async Task<(IReadOnlyList<Vehicle> Items, int TotalCount)> GetPagedAsync(
            int pageNumber,
            int pageSize,
            string? search,
            VehicleType? type,
            string? sortBy,
            bool sortDescending)
        {
            var query = db.Vehicles.AsNoTracking().AsQueryable();

            if (type.HasValue)
                query = query.Where(v => v.Type == type.Value);

            // Case-insensitive search across both plate number and vehicle model
            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                query = query.Where(v =>
                    v.PlateNumber.ToLower().Contains(term) ||
                    v.Model.ToLower().Contains(term));
            }

            // Default to Model sorting when no explicit sort column is requested
            query = sortBy?.Trim().ToLower() switch
            {
                "platenumber" => sortDescending
                    ? query.OrderByDescending(v => v.PlateNumber)
                    : query.OrderBy(v => v.PlateNumber),
                "year" => sortDescending
                    ? query.OrderByDescending(v => v.Year)
                    : query.OrderBy(v => v.Year),
                "type" => sortDescending
                    ? query.OrderByDescending(v => v.Type)
                    : query.OrderBy(v => v.Type),
                _ => sortDescending
                    ? query.OrderByDescending(v => v.Model)
                    : query.OrderBy(v => v.Model)
            };

            var totalCount = await query.CountAsync();

            var safePage = Math.Max(1, pageNumber);
            var safeSize = Math.Clamp(pageSize, 1, 100);

            var items = await query
                .Skip((safePage - 1) * safeSize)
                .Take(safeSize)
                .ToListAsync();

            return (items, totalCount);
        }

        public async Task<Vehicle?> GetByIdAsync(int id) =>
            await db.Vehicles.FirstOrDefaultAsync(v => v.Id == id);

        public async Task<Vehicle?> GetByIdWithTripsAsync(int id) =>
            await db.Vehicles
                .AsNoTracking()
                .Include(v => v.Trips)
                .FirstOrDefaultAsync(v => v.Id == id);

        public async Task<bool> PlateNumberExistsAsync(string plateNumber, int? excludeId = null)
        {
            var normalized = plateNumber.Trim().ToLower();
            return await db.Vehicles.AnyAsync(v =>
                v.PlateNumber.ToLower() == normalized &&
                (!excludeId.HasValue || v.Id != excludeId.Value));
        }

        public async Task<bool> HasTripsAsync(int vehicleId) =>
            await db.Trips.AnyAsync(t => t.VehicleId == vehicleId);

        public async Task AddAsync(Vehicle vehicle)
        {
            await db.Vehicles.AddAsync(vehicle);
            await db.SaveChangesAsync();
        }

        public async Task UpdateAsync(Vehicle vehicle)
        {
            db.Vehicles.Update(vehicle);
            await db.SaveChangesAsync();
        }

        public async Task DeleteAsync(Vehicle vehicle)
        {
            db.Vehicles.Remove(vehicle);
            await db.SaveChangesAsync();
        }
    }
}
