using SafeDrive.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace SafeDrive.Core.Service
{
    public interface INotificationService
    {
        // Create a Notification for one user
        Task NotifyUserAsync(int userId, string title, string message, string? link = null);
        // Create the same notification for every active user in a role
        Task NotifyRoleAsync(string roleName, string title, string message, string? link = null);
        // Read side 
        Task<List<NotificationResponseDto>> GetMyAsync(int userId, bool unreadOnly);
        Task<int> GetUnreadCountAsync(int userId);
        Task MarkAsReadAsync(int userId, int notificationId);
        Task MarkAllAsReadAsync(int userId);
    }
}
