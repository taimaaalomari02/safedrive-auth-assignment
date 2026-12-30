using System;
using System.Collections.Generic;
using SafeDrive.Core.Enums;

namespace SafeDrive.Core.Entities;

public class DrivingEvent
{
    public int Id { get; set; }
    public int TripId { get; set; }
    public DrivingEventType Type { get; set; }
    public EventSeverity Severity { get; set; }
    public decimal SpeedKmh { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public DateTime OccurredAt { get; set; }
    public EventReviewStatus ReviewStatus { get; set; } = EventReviewStatus.New;
    public string? DisputeReason { get; set; }
    public string? ReviewNote { get; set; }
    public int? ReviewedById { get; set; }

    public Trip? Trip { get; set; }
    public User? ReviewedBy { get; set; }
    public List<CoachingSessionEvent> CoachingSessionEvents { get; set; } = [];
}
