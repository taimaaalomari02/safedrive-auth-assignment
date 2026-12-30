namespace SafeDrive.Core.Entities;

public class CoachingSessionEvent
{
    public int Id { get; set; }
    public int CoachingSessionId { get; set; }
    public int DrivingEventId { get; set; }

    public CoachingSession? CoachingSession { get; set; }
    public DrivingEvent? DrivingEvent { get; set; }
}
