using Microsoft.EntityFrameworkCore;
using SafeDrive.Core.DTOs;
using SafeDrive.Core.Enums;
using SafeDrive.Core.Repository;
using SafeDrive.Infra.Data;

namespace SafeDrive.Infra.Repository;

public class DashboardRepository(AppDbContext db) : IDashboardRepository
{
    private static readonly DrivingEventType[] AllEventTypes = Enum.GetValues<DrivingEventType>();
    private static readonly TimeZoneInfo AmmanTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Asia/Amman");


    public async Task<KpiCardsDto> GetKpiCardsAsync(DateTime nowUtc)
    {
        var thirtyDaysAgo = nowUtc.AddDays(-30);
        var weekStart = GetWeekStartUtc(nowUtc);

        var activeDriversScores = await db.Users
            .AsNoTracking()
            .Where(u => u.IsActive
                        && u.Role != null
                        && u.Role.Name == "Driver"
                        && u.Trips.Any(t => t.Status == TripStatus.Completed
                                            && (t.EndedAt ) >= thirtyDaysAgo))
            .Select(u => u.CurrentScore)
            .ToListAsync();

        var activeDrivers = activeDriversScores.Count;

        var validScores = activeDriversScores
            .Where(s => s.HasValue)
            .Select(s => s!.Value)
            .ToList();

        decimal? fleetAverageScore = validScores.Count > 0
            ? Math.Round(validScores.Average(), 2)
            : null;

        var highRiskDrivers = await db.Users
            .AsNoTracking()
            .CountAsync(u => u.IsActive
                             && u.Role != null
                             && u.Role.Name == "Driver"
                             && u.RiskLevel == RiskLevel.High);

        var eventsThisWeek = await db.DrivingEvents
            .AsNoTracking()
            .CountAsync(e => e.OccurredAt >= weekStart
                             && e.ReviewStatus != EventReviewStatus.Dismissed);

        return new KpiCardsDto(activeDrivers, fleetAverageScore, highRiskDrivers, eventsThisWeek);
    }

    public async Task<IReadOnlyList<WeeklyScorePointDto>> GetWeeklyFleetScoresAsync(DateTime nowUtc)
    {
        var currentWeekStart = GetWeekStartUtc(nowUtc);
        var eightWeeksStart = currentWeekStart.AddDays(-7 * 7);

        var rows = await db.DriverScoreHistories
            .AsNoTracking()
            .Where(h => h.Date >= eightWeeksStart && h.Date <= nowUtc)
            .Select(h => new { h.Date, h.Score })
            .ToListAsync();

        return rows
            .GroupBy(h => GetWeekStartUtc(h.Date))
            .OrderBy(g => g.Key)
            .Select(g => new WeeklyScorePointDto(g.Key, Math.Round(g.Average(x => x.Score), 2)))
            .ToList();
    }

    public async Task<IReadOnlyList<EventTypeCountDto>> GetFleetEventsByTypeAsync(DateTime nowUtc)
    {
        var thirtyDaysAgo = nowUtc.AddDays(-30);

        var rawCounts = await db.DrivingEvents
            .AsNoTracking()
            .Where(e => e.OccurredAt >= thirtyDaysAgo
                        && e.ReviewStatus != EventReviewStatus.Dismissed)
            .GroupBy(e => e.Type)
            .Select(g => new { Type = g.Key, Count = g.Count() })
            .ToListAsync();

        var map = rawCounts.ToDictionary(x => x.Type, x => x.Count);
        return AllEventTypes
            .Select(type => new EventTypeCountDto(type, map.GetValueOrDefault(type, 0)))
            .ToList();
    }

    public async Task<DriverScorecardDto?> GetDriverScorecardAsync(int driverId, DateTime nowUtc)
    {
        var thirtyDaysAgo = nowUtc.AddDays(-30);
        var currentWeekStart = GetWeekStartUtc(nowUtc);
        var eightWeeksStart = currentWeekStart.AddDays(-7 * 7);

        var driver = await db.Users
            .AsNoTracking()
            .Where(u => u.Id == driverId && u.IsActive)
            .Select(u => new { u.CurrentScore, u.RiskLevel })
            .FirstOrDefaultAsync();

        if (driver is null)
            return null;

        var historyRows = await db.DriverScoreHistories
            .AsNoTracking()
            .Where(h => h.DriverId == driverId && h.Date >= eightWeeksStart && h.Date <= nowUtc)
            .Select(h => new { h.Date, h.Score })
            .ToListAsync();

        var weeklyScores = historyRows
            .GroupBy(h => GetWeekStartUtc(h.Date))
            .OrderBy(g => g.Key)
            .Select(g => new WeeklyScorePointDto(g.Key, Math.Round(g.Average(x => x.Score), 2)))
            .ToList();

        var rawCounts = await db.DrivingEvents
            .AsNoTracking()
            .Where(e => e.Trip.DriverId == driverId
                        && e.OccurredAt >= thirtyDaysAgo
                        && e.ReviewStatus != EventReviewStatus.Dismissed)
            .GroupBy(e => e.Type)
            .Select(g => new { Type = g.Key, Count = g.Count() })
            .ToListAsync();

        var map = rawCounts.ToDictionary(x => x.Type, x => x.Count);
        var eventsByType = AllEventTypes
            .Select(type => new EventTypeCountDto(type, map.GetValueOrDefault(type, 0)))
            .ToList();

        return new DriverScorecardDto(driver.CurrentScore, driver.RiskLevel, weeklyScores, eventsByType);
    }

    private static DateTime GetWeekStartUtc(DateTime utcDateTime)
    {
        var utc = DateTime.SpecifyKind(utcDateTime, DateTimeKind.Utc);
        var ammanTime = TimeZoneInfo.ConvertTimeFromUtc(utc, AmmanTimeZone);
        var ammanWeekStart = ammanTime.Date.AddDays(-(int)ammanTime.DayOfWeek);
        return TimeZoneInfo.ConvertTimeToUtc(ammanWeekStart, AmmanTimeZone);
    }

}
