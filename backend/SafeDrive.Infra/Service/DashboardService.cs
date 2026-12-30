using SafeDrive.Core.DTOs;
using SafeDrive.Core.Repository;
using SafeDrive.Core.Service;

namespace SafeDrive.Infra.Service;

public class DashboardService(IDashboardRepository dashboardRepository) : IDashboardService
{
    public async Task<KpiCardsDto> GetKpiCardsAsync() =>
        await dashboardRepository.GetKpiCardsAsync(DateTime.UtcNow);

    public async Task<IReadOnlyList<WeeklyScorePointDto>> GetWeeklyFleetScoresAsync() =>
        await dashboardRepository.GetWeeklyFleetScoresAsync(DateTime.UtcNow);

    public async Task<IReadOnlyList<EventTypeCountDto>> GetFleetEventsByTypeAsync() =>
        await dashboardRepository.GetFleetEventsByTypeAsync(DateTime.UtcNow);

    public async Task<DriverScorecardDto> GetDriverScorecardAsync(int driverId) =>
        await dashboardRepository.GetDriverScorecardAsync(driverId, DateTime.UtcNow)
            ?? throw new KeyNotFoundException($"Driver with ID {driverId} was not found.");
}
