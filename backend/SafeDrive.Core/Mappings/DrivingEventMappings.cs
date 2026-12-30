using SafeDrive.Core.DTOs;
using SafeDrive.Core.Entities;

namespace SafeDrive.Core.Mappings
{
    public static class DrivingEventMappings
    {
        public static DrivingEvent ToEntity(
            this CreateDrivingEventDto dto)
        {
            return new DrivingEvent
            {
                TripId = dto.TripId,
                Type = dto.Type,
                Severity = dto.Severity,
                SpeedKmh = dto.SpeedKmh,
                Latitude = dto.Latitude,
                Longitude = dto.Longitude,
                OccurredAt = dto.OccurredAt
            };
        }

        public static DrivingEventResponseDto ToDto(
            this DrivingEvent drivingEvent)
        {
            return new DrivingEventResponseDto(
                drivingEvent.Id,
                drivingEvent.TripId,
                drivingEvent.Type,
                drivingEvent.Severity,
                drivingEvent.SpeedKmh,
                drivingEvent.Latitude,
                drivingEvent.Longitude,
                drivingEvent.OccurredAt,
                drivingEvent.ReviewStatus,
                drivingEvent.DisputeReason,
                drivingEvent.ReviewNote,
                drivingEvent.ReviewedBy?.FullName
            );
        }
    }
}