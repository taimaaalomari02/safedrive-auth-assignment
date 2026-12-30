using SafeDrive.Core.DTOs;
using SafeDrive.Core.Entities;
using SafeDrive.Core.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace SafeDrive.Core.Mappings
{
    public static class CoachingSessionMappings
    {
        public static CoachingSession ToEntity(this CreateCoachingSessionDto dto, int managerId)
        {
            return new CoachingSession
            {
                DriverId = dto.DriverId,
                ManagerId = managerId,
                ScheduledAt = dto.ScheduledAt.ToUniversalTime(),
                Topic = dto.Topic.Trim(),
                Status = CoachingSessionStatus.Scheduled,
                CoachingSessionEvents = dto.EventIds
                    .Distinct()
                    .Select(eventId => new CoachingSessionEvent
                    {
                        DrivingEventId = eventId
                    })
                    .ToList()
            };
        }

        public static CoachingSessionResponseDto ToDto(this CoachingSession session)
        {
            return new CoachingSessionResponseDto(
                Id: session.Id,
                DriverId: session.DriverId,
                DriverName: session.Driver?.FullName ?? string.Empty,
                ManagerId: session.ManagerId,
                ManagerName: session.Manager?.FullName ?? string.Empty,
                ScheduledAt: session.ScheduledAt,
                Topic: session.Topic,
                Status: session.Status,
                Notes: session.Notes,
                LinkedEvents: session.CoachingSessionEvents?
            .Where(cse => cse.DrivingEvent != null)
            .Select(cse => new CoachingSessionEventDto(
                EventId: cse.DrivingEventId,
                TripId: cse.DrivingEvent!.TripId,
                Type: cse.DrivingEvent.Type,
                Severity: cse.DrivingEvent.Severity,
                SpeedKmh: cse.DrivingEvent.SpeedKmh,
                OccurredAt: cse.DrivingEvent.OccurredAt,
                ReviewStatus: cse.DrivingEvent.ReviewStatus))
            .ToList() ?? []
            );
        }
    }
}
