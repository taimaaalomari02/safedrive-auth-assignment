using SafeDrive.Core.DTOs;
using SafeDrive.Core.Entities;
using SafeDrive.Core.Enums;

namespace SafeDrive.Core.Mappings;

public static class LiveEventMappings
{
    public static LiveEventDto ToLiveEventDto(this DrivingEvent e)
    {
        return new LiveEventDto(
            e.Id,
            e.TripId,
            e.Trip?.Driver?.FullName ?? string.Empty,
            e.Type.ToString(),
            e.Severity.ToString(),
            e.Severity == EventSeverity.High,
            Convert.ToDecimal(e.SpeedKmh),
            Convert.ToDouble(e.Latitude),
            Convert.ToDouble(e.Longitude),
            e.OccurredAt);
    }
}