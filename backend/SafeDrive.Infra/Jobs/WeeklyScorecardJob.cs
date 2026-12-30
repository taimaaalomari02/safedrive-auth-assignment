using Hangfire;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SafeDrive.Core.Enums;
using SafeDrive.Core.Service;
using SafeDrive.Infra.Data;

namespace SafeDrive.Infra.Jobs;

public class WeeklyScorecardJob(
    AppDbContext db,
    IEmailSender emailSender,
    ILogger<WeeklyScorecardJob> logger)
{
    private static readonly TimeZoneInfo AmmanTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Asia/Amman");

    [AutomaticRetry(Attempts = 3)]
    public async Task ExecuteAsync()
    {
        var weekStartUtc = GetLastSevenDaysStartInAmmanUtc(DateTime.UtcNow);

        var drivers = await db.Users
            .AsNoTracking()
            .Where(u => u.IsActive && u.Role != null && u.Role.Name == "Driver")
            .Select(u => new
            {
                u.Id,
                u.FullName,
                u.Email,
                u.CurrentScore,
                u.RiskLevel,
                TopEvents = db.DrivingEvents
                    .Where(e => e.Trip.DriverId == u.Id
                                && e.OccurredAt >= weekStartUtc
                                && e.ReviewStatus != EventReviewStatus.Dismissed)
                    .GroupBy(e => e.Type)
                    .OrderByDescending(g => g.Count())
                    .Select(g => new { Type = g.Key, Count = g.Count() })
                    .Take(3)
                    .ToList()
            })
            .ToListAsync();

        var failed = 0;

        foreach (var d in drivers)
        {
            var scoreText = d.CurrentScore.HasValue ? $"{d.CurrentScore.Value}/100" : "No data";
            var eventsText = d.TopEvents.Count > 0
                ? string.Join(", ", d.TopEvents.Select(e => $"{e.Type} ({e.Count})"))
                : "None — great job!";

            var body = $"""
                Hello {d.FullName},

                Here is your weekly SafeDrive safety summary:
                - Current 30-Day Score: {scoreText}
                - Risk Level: {d.RiskLevel}
                - Top Event Types This Week: {eventsText}

                Drive safely!
                SafeDrive Team
                """;

            try
            {
                await emailSender.SendAsync(d.Email, "Your Weekly SafeDrive Scorecard", body);
            }
            catch (Exception ex)
            {
                failed++;
                logger.LogWarning(ex, "Failed to send weekly scorecard email to {Email}", d.Email);
            }
        }

        if (drivers.Count > 0 && failed == drivers.Count)
            throw new InvalidOperationException("All weekly scorecard emails failed.");
    }

    private static DateTime GetLastSevenDaysStartInAmmanUtc(DateTime utcNow)
    {
        var ammanNow = TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utcNow, DateTimeKind.Utc), AmmanTimeZone);
        var ammanStart = ammanNow.Date.AddDays(-7);
        return TimeZoneInfo.ConvertTimeToUtc(ammanStart, AmmanTimeZone);
    }
}
