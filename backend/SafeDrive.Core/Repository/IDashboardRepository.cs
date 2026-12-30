using SafeDrive.Core.DTOs;

namespace SafeDrive.Core.Repository;

public interface IDashboardRepository
{
    Task<KpiCardsDto> GetKpiCardsAsync(DateTime nowUtc);
    Task<IReadOnlyList<WeeklyScorePointDto>> GetWeeklyFleetScoresAsync(DateTime nowUtc);
    Task<IReadOnlyList<EventTypeCountDto>> GetFleetEventsByTypeAsync(DateTime nowUtc);
    Task<DriverScorecardDto?> GetDriverScorecardAsync(int driverId, DateTime nowUtc);
}
