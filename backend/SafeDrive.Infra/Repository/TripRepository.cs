using Npgsql;
using SafeDrive.Core.Exceptions;
using Microsoft.EntityFrameworkCore;
using SafeDrive.Core.Entities;
using SafeDrive.Core.Enums;
using SafeDrive.Core.Repository;
using SafeDrive.Infra.Data;

namespace SafeDrive.Infra.Repository
{
    public class TripRepository(AppDbContext db) : ITripRepository
    {
        public async Task<bool> HasActiveTripAsync(int driverId)
        {
            return await db.Trips.AnyAsync(t =>
                t.DriverId == driverId &&
                t.Status == TripStatus.InProgress);
        }

        public async Task<bool> VehicleExistsAsync(int vehicleId)
        {
            return await db.Vehicles.AnyAsync(v =>
                v.Id == vehicleId);
        }

        public async Task<Trip> StartTripAsync(Trip trip)
        {
            await db.Trips.AddAsync(trip);

            try
            {
                await db.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (
                ex.InnerException is PostgresException pgEx &&
                pgEx.SqlState == PostgresErrorCodes.UniqueViolation &&
                pgEx.ConstraintName == "IX_Trips_DriverId_InProgress")
            {
                throw new AppExceptions.ConflictException(
                    "Driver already has a trip in progress");
            }

            return await db.Trips
                .Include(t => t.Driver)
                .Include(t => t.Vehicle)
                .FirstAsync(t => t.Id == trip.Id);
        }
        public async Task<Trip?> GetDriverTripAsync(
int tripId, int driverId)
        {
            return await db.Trips
                .AsNoTracking()
                .Include(t => t.Driver)
                .Include(t => t.Vehicle)
                .FirstOrDefaultAsync(t =>
                    t.Id == tripId &&
                    t.DriverId == driverId);
        }

        public async Task<bool> CompleteTripAsync(
            int tripId,
            int driverId,
            decimal distanceKm,
            DateTime endedAt)
        {
            var affectedRows = await db.Trips
                .Where(t =>
                    t.Id == tripId &&
                    t.DriverId == driverId &&
                    t.Status == TripStatus.InProgress)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(t => t.DistanceKm, (decimal?)distanceKm)
                    .SetProperty(t => t.EndedAt, (DateTime?)endedAt)
                    .SetProperty(t => t.Status, TripStatus.Completed));

            return affectedRows == 1;
        }

        public async Task<T> ExecuteInTransactionAsync<T>(
            Func<Task<T>> operation)
        {
            await using var transaction =
                await db.Database.BeginTransactionAsync();

            var result = await operation();

            await transaction.CommitAsync();

            return result;
        }
        public async Task<(IReadOnlyList<Trip> Items, int TotalCount)>
    GetPagedAsync(
        int pageNumber,
        int pageSize,
        int? driverId,
        int? vehicleId,
        DateOnly? fromDate,
        DateOnly? toDate,
        decimal? minScore,
        decimal? maxScore,
        string? sortBy,
        bool sortDescending)
        {
            var query = db.Trips
                .AsNoTracking()
                .AsQueryable();

            if (driverId.HasValue)
                query = query.Where(t =>
                    t.DriverId == driverId.Value);

            if (vehicleId.HasValue)
                query = query.Where(t =>
                    t.VehicleId == vehicleId.Value);

            if (fromDate.HasValue)
            {
                var start = fromDate.Value.ToDateTime(
                    TimeOnly.MinValue, DateTimeKind.Utc);

                query = query.Where(t => t.StartedAt >= start);
            }

            if (toDate.HasValue &&
                toDate.Value < DateOnly.MaxValue)
            {
                var end = toDate.Value.AddDays(1).ToDateTime(
                    TimeOnly.MinValue, DateTimeKind.Utc);

                query = query.Where(t => t.StartedAt < end);
            }

            if (minScore.HasValue)
                query = query.Where(t =>
                    t.Score.HasValue &&
                    t.Score.Value >= minScore.Value);

            if (maxScore.HasValue)
                query = query.Where(t =>
                    t.Score.HasValue &&
                    t.Score.Value <= maxScore.Value);

            var totalCount = await query.CountAsync();

            IOrderedQueryable<Trip> orderedQuery =
                sortBy?.Trim().ToLowerInvariant() switch
                {
                    "score" => sortDescending
                        ? query.OrderBy(t => t.Score == null)
                            .ThenByDescending(t => t.Score)
                        : query.OrderBy(t => t.Score == null)
                            .ThenBy(t => t.Score),

                    "distancekm" => sortDescending
                        ? query.OrderByDescending(t => t.DistanceKm)
                        : query.OrderBy(t => t.DistanceKm),

                    "id" => sortDescending
                        ? query.OrderByDescending(t => t.Id)
                        : query.OrderBy(t => t.Id),

                    _ => sortDescending
                        ? query.OrderByDescending(t => t.StartedAt)
                        : query.OrderBy(t => t.StartedAt)
                };

            var skip = (long)(pageNumber - 1) * pageSize;

            if (skip >= totalCount)
                return (Array.Empty<Trip>(), totalCount);

            var items = await orderedQuery
                .ThenBy(t => t.Id)
                .Skip((int)skip)
                .Take(pageSize)
                .Include(t => t.Driver)
                .Include(t => t.Vehicle)
                .ToListAsync();

            return (items, totalCount);
        }
        public async Task<Trip?> GetTripDetailsAsync(
    int tripId, int? driverId)
        {
            var query = db.Trips
                .AsNoTracking()
                .Where(t => t.Id == tripId);

            if (driverId.HasValue)
                query = query.Where(t =>
                    t.DriverId == driverId.Value);

            return await query
                .Include(t => t.Driver)
                .Include(t => t.Vehicle)
                .Include(t => t.DrivingEvents)
                    .ThenInclude(e => e.ReviewedBy)
                .FirstOrDefaultAsync();
        }
    }
}