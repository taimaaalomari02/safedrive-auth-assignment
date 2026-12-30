using SafeDrive.Core.DTOs;

namespace SafeDrive.Core.Service;

public interface IDashboardService
{
    Task<KpiCardsDto> GetKpiCardsAsync();
    Task<IReadOnlyList<WeeklyScorePointDto>> GetWeeklyFleetScoresAsync();
    Task<IReadOnlyList<EventTypeCountDto>> GetFleetEventsByTypeAsync();
    Task<DriverScorecardDto> GetDriverScorecardAsync(int driverId);
}
