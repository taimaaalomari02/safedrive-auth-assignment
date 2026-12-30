using SafeDrive.Core.Enums;

namespace SafeDrive.Core.DTOs
{
    public record CreateDrivingEventDto(int TripId, DrivingEventType Type, EventSeverity Severity, decimal SpeedKmh, double Latitude, double Longitude, DateTime OccurredAt);
    public record DisputeDrivingEventDto(string DisputeReason);
    public record DismissDrivingEventDto(string ReviewNote);
    public record DrivingEventResponseDto(
    int Id,
    int TripId,
    DrivingEventType Type,
    EventSeverity Severity,
    decimal SpeedKmh,
    double Latitude,
    double Longitude,
    DateTime OccurredAt,
    EventReviewStatus ReviewStatus,
    string? DisputeReason,
    string? ReviewNote,
    string? ReviewerName );
}
