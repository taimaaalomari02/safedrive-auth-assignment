using System;
using System.Collections.Generic;
using SafeDrive.Core.Enums;

namespace SafeDrive.Core.Entities;

public class CoachingSession
{
    public int Id { get; set; }
    public int DriverId { get; set; }
    public int ManagerId { get; set; }
    public DateTime ScheduledAt { get; set; }
    public string Topic { get; set; } = string.Empty;
    public CoachingSessionStatus Status { get; set; } = CoachingSessionStatus.Scheduled;
    public string? Notes { get; set; }

    public User? Driver { get; set; }
    public User? Manager { get; set; }
    public List<CoachingSessionEvent> CoachingSessionEvents { get; set; } = [];
}
