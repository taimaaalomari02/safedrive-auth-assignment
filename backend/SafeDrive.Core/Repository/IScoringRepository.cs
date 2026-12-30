using SafeDrive.Core.Entities;
using SafeDrive.Core.Enums;

namespace SafeDrive.Core.Repository;

public interface IScoringRepository
{
    Task<Dictionary<DrivingEventType, int>> GetActivePenaltiesAsync();
    Task<List<DrivingEvent>?> GetTripEventsForScoringAsync(int tripId);
    Task UpdateTripScoreAsync(int tripId, decimal score);
    Task<RiskLevel?> GetDriverRiskLevelAsync(int driverId);
    Task<List<(decimal Score, decimal DistanceKm)>> GetCompletedDriverTripsSinceAsync(int driverId, DateTime since);
    Task UpdateDriverScoreAndRiskAsync(int driverId, decimal? score, RiskLevel riskLevel);
    Task UpsertDriverScoreHistoryAsync(int driverId, DateTime todayUtc, decimal score);
    Task<int?> GetTripDriverIdAsync(int tripId);
    Task<List<int>> GetActiveDriverIdsAsync();
}
