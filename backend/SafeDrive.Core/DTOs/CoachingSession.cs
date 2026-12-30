using SafeDrive.Core.Enums;

namespace SafeDrive.Core.DTOs
{

    //Safety Manager
    public record CreateCoachingSessionDto(
    int DriverId,
    DateTime ScheduledAt,
    string Topic,
    List<int> EventIds
    );

    public record RescheduleCoachingSessionDto(
        DateTime ScheduledAt
    );

    public record CompleteCoachingSessionDto(
        string Notes
    );

    public record CoachingSessionResponseDto(
    int Id,
    int DriverId,
    string DriverName,
    int ManagerId,
    string ManagerName,
    DateTime ScheduledAt,
    string Topic,
    CoachingSessionStatus Status,
    string? Notes,
    List<CoachingSessionEventDto> LinkedEvents
    );

    public record CoachingSessionEventDto(
    int EventId,
    int TripId,
    DrivingEventType Type,
    EventSeverity Severity,
    decimal SpeedKmh,
    DateTime OccurredAt,
    EventReviewStatus ReviewStatus);
}
