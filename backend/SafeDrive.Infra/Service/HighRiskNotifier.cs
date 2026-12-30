using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SafeDrive.Core.Entities;
using SafeDrive.Core.Service;
using SafeDrive.Infra.Data;

namespace SafeDrive.Infra.Service;

public class HighRiskNotifier(AppDbContext db, ILogger<HighRiskNotifier> logger) : IHighRiskNotifier
{
    private const string AlertTitle = "High-Risk Driver Alert";

    public async Task NotifyHighRiskDriversAsync(IEnumerable<int> driverIds)
    {
        var distinctIds = driverIds.Distinct().ToList();
        if (distinctIds.Count == 0)
            return;

        var managerIds = await db.Users
            .AsNoTracking()
            .Where(u => u.IsActive && u.Role != null && u.Role.Name == "SafetyManager")
            .Select(u => u.Id)
            .ToListAsync();

        if (managerIds.Count == 0)
        {
            logger.LogWarning("No active SafetyManagers found to notify.");
            return;
        }

        var drivers = await db.Users
            .AsNoTracking()
            .Where(u => distinctIds.Contains(u.Id))
            .Select(u => new { u.Id, u.FullName, u.CurrentScore })
            .ToListAsync();

        var dayStart = DateTime.SpecifyKind(DateTime.UtcNow.Date, DateTimeKind.Utc);
        var existingLinksToday = await db.Notifications
            .AsNoTracking()
            .Where(n => n.CreatedAt >= dayStart && n.Title == AlertTitle && n.Link != null)
            .Select(n => n.Link!)
            .Distinct()
            .ToListAsync();

        var notifications = new List<Notification>();

        foreach (var driver in drivers)
        {
            var link = $"/drivers/{driver.Id}";
            if (existingLinksToday.Contains(link))
                continue;

            var scoreText = driver.CurrentScore.HasValue ? $"{driver.CurrentScore.Value:F2}" : "N/A";

            foreach (var managerId in managerIds)
            {
                notifications.Add(new Notification
                {
                    UserId = managerId,
                    Title = AlertTitle,
                    Message = $"Driver {driver.FullName} is at High risk (Score: {scoreText}).",
                    Link = link,
                    IsRead = false,
                    CreatedAt = DateTime.UtcNow
                });
            }
        }

        if (notifications.Count > 0)
        {
            await db.Notifications.AddRangeAsync(notifications);
            await db.SaveChangesAsync();
        }

        logger.LogInformation("Sent {Count} high-risk notifications.", notifications.Count);
    }
}
