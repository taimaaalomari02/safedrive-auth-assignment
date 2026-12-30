using Microsoft.EntityFrameworkCore;
using SafeDrive.Core.Entities;
using SafeDrive.Core.Enums;
using SafeDrive.Core.Repository;
using SafeDrive.Infra.Data;

namespace SafeDrive.Infra.Repository;

public class ScoringRepository(AppDbContext db) : IScoringRepository
{
    public async Task<Dictionary<DrivingEventType, int>> GetActivePenaltiesAsync()
    {
        return await db.ScoreRules
            .AsNoTracking()
            .Where(r => r.IsActive)
            .ToDictionaryAsync(r => r.EventType, r => r.PenaltyPoints);
        // This line retrieves all active score rules from db & converts them into a dictionary
        // where the key is DrivingEventType & value is PenaltyPoints.
    }

    public async Task<List<DrivingEvent>?> GetTripEventsForScoringAsync(int tripId)
    {
        return await db.Trips
            .AsNoTracking()
            .Where(t => t.Id == tripId)
            .Select(t => t.DrivingEvents
                .Select(e => new DrivingEvent
                {
                    Type = e.Type,
                    Severity = e.Severity,
                    ReviewStatus = e.ReviewStatus
                })
                .ToList())
            .FirstOrDefaultAsync();
    }

    public async Task UpdateTripScoreAsync(int tripId, decimal score)
    {
        await db.Trips
            .Where(t => t.Id == tripId)
            .ExecuteUpdateAsync(s => s.SetProperty(t => t.Score, score));
    }
    public async Task<RiskLevel?> GetDriverRiskLevelAsync(int driverId)
    {
        return await db.Users.AsNoTracking()
            .Where(u => u.Id == driverId)
            .Select(u => (RiskLevel?) u.RiskLevel)
            .FirstOrDefaultAsync();
    }
    public async Task<List<(decimal Score, decimal DistanceKm)>> GetCompletedDriverTripsSinceAsync(int driverId, DateTime since)
    {
        var rows = await db.Trips
            .AsNoTracking()
            .Where(t => t.DriverId == driverId
                        && t.Status == TripStatus.Completed
                        && t.Score != null
                        && t.EndedAt >= since)
            .Select(t => new
            {
                Score = t.Score!.Value,
                Distance = t.DistanceKm ?? 0m
            })
            .ToListAsync();

        return rows.Select(x => (x.Score, x.Distance)).ToList();
    }

    public async Task UpdateDriverScoreAndRiskAsync(int driverId, decimal? score, RiskLevel riskLevel)
    {
        await db.Users
          .Where(u => u.Id == driverId)
          .ExecuteUpdateAsync(s => s
        .SetProperty(u => u.CurrentScore, score)
        .SetProperty(u => u.RiskLevel, riskLevel));

    }
    public async Task UpsertDriverScoreHistoryAsync(int driverId, DateTime todayUtc, decimal score)
    {
        var dayStart = DateTime.SpecifyKind(todayUtc.Date, DateTimeKind.Utc);
        var dayEnd = dayStart.AddDays(1);
        var existing = await db.DriverScoreHistories
        .FirstOrDefaultAsync(h => h.DriverId == driverId && h.Date >= dayStart && h.Date < dayEnd);
        if (existing is null)
        {
            var newHistory = new DriverScoreHistory
            {
                DriverId = driverId,
                Date = dayStart,
                Score = score
            };
            await db.DriverScoreHistories.AddAsync(newHistory);
        }
        else
        { existing.Score = score; }
        await db.SaveChangesAsync();
    }
    public async Task<int?> GetTripDriverIdAsync(int tripId)
    {
        return await db.Trips.AsNoTracking()
            .Where(t => t.Id == tripId).Select(t => (int?)t.DriverId).FirstOrDefaultAsync();
    }
    public async Task<List<int>> GetActiveDriverIdsAsync()
    {
        return await db.Users.AsNoTracking()
            .Where(u=> u.IsActive && u.Role.Name=="Driver").Select(u => u.Id).ToListAsync();
    }
}
