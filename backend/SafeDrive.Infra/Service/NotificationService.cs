using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SafeDrive.Core.DTOs;
using SafeDrive.Core.Entities;
using SafeDrive.Core.Service;
using SafeDrive.Infra.Data;

namespace SafeDrive.Infra.Service;

public class NotificationService(
    AppDbContext db,
    IEmailSender emailSender,
    ILogger<NotificationService> logger) : INotificationService
{
    public async Task NotifyUserAsync(int userId, string title, string message, string? link = null)
    {
        // 1) Save the in-app notification
        db.Notifications.Add(new Notification
        {
            UserId = userId,
            Title = title,
            Message = message,
            Link = link,
            IsRead = false,
            CreatedAt = DateTime.UtcNow
        });
        await db.SaveChangesAsync();

        // 2) Send the same notification by email
        var email = await db.Users
            .AsNoTracking()
            .Where(u => u.Id == userId && u.IsActive)
            .Select(u => u.Email)
            .FirstOrDefaultAsync();

        await TrySendEmailAsync(email, title, message);
    }

    public async Task NotifyRoleAsync(string roleName, string title, string message, string? link = null)
    {
        var users = await db.Users
            .AsNoTracking()
            .Where(u => u.IsActive && u.Role != null && u.Role.Name == roleName)
            .Select(u => new { u.Id, u.Email })
            .ToListAsync();

        if (users.Count == 0)
            return;

        // 1) Save one in-app notification per user
        var now = DateTime.UtcNow;
        db.Notifications.AddRange(users.Select(u => new Notification
        {
            UserId = u.Id,
            Title = title,
            Message = message,
            Link = link,
            IsRead = false,
            CreatedAt = now
        }));
        await db.SaveChangesAsync();

        // 2) Email each user
        foreach (var user in users)
            await TrySendEmailAsync(user.Email, title, message);
    }

    public async Task<List<NotificationResponseDto>> GetMyAsync(int userId, bool unreadOnly)
    {
        var query = db.Notifications.AsNoTracking().Where(n => n.UserId == userId);

        if (unreadOnly)
            query = query.Where(n => !n.IsRead);

        return await query
            .OrderByDescending(n => n.CreatedAt)
            .Take(50)
            .Select(n => new NotificationResponseDto(n.Id, n.Title, n.Message, n.Link, n.IsRead, n.CreatedAt))
            .ToListAsync();
    }

    public async Task<int> GetUnreadCountAsync(int userId)
    {
        return await db.Notifications.CountAsync(n => n.UserId == userId && !n.IsRead);
    }

    public async Task MarkAsReadAsync(int userId, int notificationId)
    {
        var notification = await db.Notifications
            .FirstOrDefaultAsync(n => n.Id == notificationId && n.UserId == userId)
            ?? throw new KeyNotFoundException("Notification not found");

        notification.IsRead = true;
        await db.SaveChangesAsync();
    }

    public async Task MarkAllAsReadAsync(int userId)
    {
        await db.Notifications
            .Where(n => n.UserId == userId && !n.IsRead)
            .ExecuteUpdateAsync(s => s.SetProperty(n => n.IsRead, true));
    }

    // The notification is already saved, so a failed email must never break the request.
    private async Task TrySendEmailAsync(string? email, string title, string message)
    {
        if (string.IsNullOrWhiteSpace(email))
            return;

        try
        {
            await emailSender.SendAsync(email, title, message);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Could not send notification email to {Email}", email);
        }
    }
}