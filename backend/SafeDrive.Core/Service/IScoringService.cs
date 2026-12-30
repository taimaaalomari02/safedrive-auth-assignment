using SafeDrive.Core.DTOs;

namespace SafeDrive.Core.Service
{
    public interface IScoringService
    {
        Task<decimal> RecalculateTripAsync(int tripId);
        Task<DriverScoreResult> RecalculateDriverAsync(int driverId, bool saveHistory = false);
        Task<DriverScoreResult> RecalculateTripAndDriverAsync(int tripId);
        Task<List<int>> RecalculateAllDriversAsync();
    }
}
