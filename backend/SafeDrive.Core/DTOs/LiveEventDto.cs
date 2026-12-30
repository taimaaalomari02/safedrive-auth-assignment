namespace SafeDrive.Core.DTOs
{
    public record LiveEventDto
    (
    int EventId,
    int TripId,
    string DriverName,
    string Type,
    string Severity,
    bool IsHighSeverity,
    decimal SpeedKmh,
    double Latitude,
    double Longitude,
    DateTime OccurredAt
    );
}
