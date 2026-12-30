using SafeDrive.Core.Entities;

namespace SafeDrive.Core.Repository
{
    public interface ITripRepository
    {
        Task<bool> HasActiveTripAsync(int driverId);

        Task<bool> VehicleExistsAsync(int vehicleId);

        Task<Trip> StartTripAsync(Trip trip);
        Task<Trip?> GetDriverTripAsync(
    int tripId, int driverId);

        Task<bool> CompleteTripAsync(
            int tripId,
            int driverId,
            decimal distanceKm,
            DateTime endedAt);

        Task<T> ExecuteInTransactionAsync<T>(
            Func<Task<T>> operation);
        Task<(IReadOnlyList<Trip> Items, int TotalCount)>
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
        bool sortDescending);
        Task<Trip?> GetTripDetailsAsync(
    int tripId, int? driverId);
    }
}