using FluentValidation;
using SafeDrive.Core.DTOs;
using SafeDrive.Core.DTOs.Common;
using SafeDrive.Core.Enums;
using SafeDrive.Core.Exceptions;
using SafeDrive.Core.Repository;
using SafeDrive.Core.Service;
using SafeDrive.Core.Mappings;
using System;
using System.Collections.Generic;
using System.Text;

namespace SafeDrive.Infra.Service
{
    public class CoachingSessionService(
    ICoachingSessionRepository coachingSessionRepository,
    IValidator<CreateCoachingSessionDto> createValidator,
    IValidator<RescheduleCoachingSessionDto> rescheduleValidator,
    IValidator<CompleteCoachingSessionDto> completeValidator)
    : ICoachingSessionService
    {
        public async Task<CoachingSessionResponseDto> ScheduleAsync(int managerId, CreateCoachingSessionDto dto)
        {
            await createValidator.ValidateAndThrowAsync(dto);

            var driver = await coachingSessionRepository.GetUserByIdAsync(dto.DriverId);
            if (driver == null)
                throw new KeyNotFoundException("Driver not found.");

            if (driver.Role?.Name != "Driver")
                throw new AppExceptions.BadRequestException(
                    "Coaching sessions can only be scheduled for users with the Driver role.");
           
            if (!driver.IsActive)
                throw new AppExceptions.BadRequestException(
                    "Cannot schedule a coaching session for a deactivated driver.");
            
            // Deduplicate IDs so repeated values in the request don't trigger a false count mismatch,
            // and verify every event exists and belongs to the target driver.
            var distinctEventIds = dto.EventIds.Distinct().ToList();
            var driverEvents = await coachingSessionRepository.GetDriverEventsByIdsAsync(dto.DriverId, distinctEventIds);

            if (driverEvents.Count != distinctEventIds.Count)
                throw new AppExceptions.BadRequestException(
                    "One or more EventIds do not exist or do not belong to the specified driver.");
            
            var scheduledAtUtc = dto.ScheduledAt.ToUniversalTime();
            if (await coachingSessionRepository.HasScheduledConflictAsync(dto.DriverId, managerId, scheduledAtUtc))
                throw new AppExceptions.ConflictException(
                    "A coaching session is already scheduled for this driver or manager at the specified time.");

            var session = dto.ToEntity(managerId);
            var created = await coachingSessionRepository.CreateAsync(session);

            return created.ToDto();
        }
        
        public async Task<CoachingSessionResponseDto> RescheduleAsync(int sessionId, RescheduleCoachingSessionDto dto)
        {
            await rescheduleValidator.ValidateAndThrowAsync(dto);

            var session = await coachingSessionRepository.GetByIdWithDetailsAsync(sessionId);
            if (session == null)
                throw new KeyNotFoundException("Coaching session not found.");

            if (session.Status != CoachingSessionStatus.Scheduled)
                throw new AppExceptions.BadRequestException(
                    $"Only sessions with status '{CoachingSessionStatus.Scheduled}' can be rescheduled.");

            var newScheduledAtUtc = dto.ScheduledAt.ToUniversalTime();
            if (await coachingSessionRepository.HasScheduledConflictAsync(session.DriverId, session.ManagerId, newScheduledAtUtc, session.Id))
                throw new AppExceptions.ConflictException(
                    "A coaching session is already scheduled for this driver or manager at the specified time.");

            session.ScheduledAt = newScheduledAtUtc;
            await coachingSessionRepository.UpdateAsync(session);

            return session.ToDto();
        }

        public async Task<CoachingSessionResponseDto> CompleteAsync(int sessionId, CompleteCoachingSessionDto dto)
        {
            await completeValidator.ValidateAndThrowAsync(dto);

            var session = await coachingSessionRepository.GetByIdWithDetailsAsync(sessionId);
            if (session == null)
                throw new KeyNotFoundException("Coaching session not found.");

            if (session.Status != CoachingSessionStatus.Scheduled)
                throw new AppExceptions.BadRequestException(
                    $"Only sessions with status '{CoachingSessionStatus.Scheduled}' can be marked as completed.");

            session.Status = CoachingSessionStatus.Completed;
            session.Notes = dto.Notes.Trim();
            await coachingSessionRepository.UpdateAsync(session);

            return session.ToDto();
        }

        public async Task<CoachingSessionResponseDto> MarkMissedAsync(int sessionId)
        {
            var session = await coachingSessionRepository.GetByIdWithDetailsAsync(sessionId);
            if (session == null)
                throw new KeyNotFoundException("Coaching session not found.");

            if (session.Status != CoachingSessionStatus.Scheduled)
                throw new AppExceptions.BadRequestException(
                    $"Only sessions with status '{CoachingSessionStatus.Scheduled}' can be marked as missed.");

            if (DateTime.UtcNow <= session.ScheduledAt)
                throw new AppExceptions.BadRequestException(
                    "A coaching session can only be marked as missed after its scheduled time.");

            session.Status = CoachingSessionStatus.Missed;
            await coachingSessionRepository.UpdateAsync(session);

            return session.ToDto();
        }
        public async Task<CoachingSessionResponseDto> GetByIdAsync(int sessionId, int requesterId, string requesterRole)
        {
            var session = await coachingSessionRepository.GetByIdWithDetailsAsync(sessionId);
            if (session == null)
                throw new KeyNotFoundException("Coaching session not found.");

            if (requesterRole == "Driver" && session.DriverId != requesterId)
                throw new KeyNotFoundException("Coaching session not found.");

            return session.ToDto();
        }

        public async Task<PagedResponseDto<CoachingSessionResponseDto>> GetAllAsync(
            int pageNumber,
            int pageSize,
            int requesterId,
            string requesterRole,
            int? driverId = null,
            CoachingSessionStatus? status = null)
        {
            pageNumber = pageNumber < 1 ? 1 : pageNumber;
            pageSize = pageSize is < 1 or > 100 ? 10 : pageSize;
            // Drivers can only ever query their own sessions; Managers/Admins can filter by any driverId
            int? driverFilter = requesterRole == "Driver" ? requesterId : driverId;
            var (sessions, totalCount) = await coachingSessionRepository
                .GetPagedWithDetailsAsync(pageNumber, pageSize, driverFilter, status);

            var items = sessions.Select(s => s.ToDto()).ToList();
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            return new PagedResponseDto<CoachingSessionResponseDto>(
                Items: items,
                PageNumber: pageNumber,
                PageSize: pageSize,
                TotalCount: totalCount,
                TotalPages: totalPages);
        }
    }
}
