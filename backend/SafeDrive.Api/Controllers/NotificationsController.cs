using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SafeDrive.Core.DTOs;
using SafeDrive.Core.Service;

namespace SafeDrive.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class NotificationsController(INotificationService notificationService) : ControllerBase
{
    // GET /api/Notifications?unreadOnly=true
    [HttpGet]
    public async Task<ActionResult<List<NotificationResponseDto>>> GetMine([FromQuery] bool unreadOnly = false)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized();

        return Ok(await notificationService.GetMyAsync(userId, unreadOnly));
    }

    // GET /api/Notifications/unread-count   (the number on the navbar bell)
    [HttpGet("unread-count")]
    public async Task<ActionResult<int>> GetUnreadCount()
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized();

        return Ok(await notificationService.GetUnreadCountAsync(userId));
    }

    // POST /api/Notifications/5/read
    [HttpPost("{id:int}/read")]
    public async Task<IActionResult> MarkAsRead(int id)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized();

        await notificationService.MarkAsReadAsync(userId, id);
        return NoContent();
    }

    // POST /api/Notifications/read-all
    [HttpPost("read-all")]
    public async Task<IActionResult> MarkAllAsRead()
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized();

        await notificationService.MarkAllAsReadAsync(userId);
        return NoContent();
    }

    private bool TryGetUserId(out int userId)
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(value, out userId) && userId > 0;
    }
}