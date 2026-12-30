using FluentValidation;
using SafeDrive.Core.DTOs;
using SafeDrive.Core.Enums;
using SafeDrive.Core.Exceptions;
using SafeDrive.Core.Mappings;
using SafeDrive.Core.Repository;
using SafeDrive.Core.Service;
using Hangfire;
using SafeDrive.Infra.Jobs;

namespace SafeDrive.Infra.Service
{

    public class DrivingEventService(
     IDrivingEventRepository drivingEventRepository,
     IValidator<CreateDrivingEventDto> validator,
     ILiveMonitoringService liveMonitoringService,
     IValidator<DisputeDrivingEventDto> disputeValidator,
     IValidator<DismissDrivingEventDto> dismissValidator,
     IBackgroundJobClient backgroundJobs,
     ITripRepository tripRepository,
     INotificationService notificationService)
     : IDrivingEventService
    {
        public async Task<DrivingEventResponseDto> CreateAsync(
            int driverId, CreateDrivingEventDto dto)
        {
            await validator.ValidateAndThrowAsync(dto);

            var trip = await drivingEventRepository
                .GetDriverTripAsync(dto.TripId, driverId);

            if (trip == null)
                throw new KeyNotFoundException(
                    "Trip not found");

            if (trip.Status != TripStatus.InProgress)
                throw new AppExceptions.BadRequestException(
                    "Trip is not in progress");

            if (dto.OccurredAt.Kind == DateTimeKind.Unspecified)
                throw new AppExceptions.BadRequestException(
                    "Event time must include a time zone");

            var drivingEvent = dto.ToEntity();

            drivingEvent.OccurredAt =
                dto.OccurredAt.ToUniversalTime();

            drivingEvent.ReviewStatus =
                EventReviewStatus.New;

            var createdEvent = await drivingEventRepository
                .CreateAsync(drivingEvent);

            createdEvent.Trip = trip;
            await liveMonitoringService.BroadcastEventAsync(
                createdEvent.ToLiveEventDto());

            if (createdEvent.Severity == EventSeverity.High)
            {
                await notificationService.NotifyRoleAsync(
                    "SafetyManager",
                    "High-severity driving event",
                    $"{trip.Driver?.FullName ?? "A driver"} had a {createdEvent.Type} event (High severity).",
                    $"/trips/{createdEvent.TripId}");
            }

            return createdEvent.ToDto();

        }
        public async Task<DrivingEventResponseDto> DisputeAsync(
    int driverId,
    int eventId,
    DisputeDrivingEventDto dto)
        {
            await disputeValidator.ValidateAndThrowAsync(dto);

            if (eventId <= 0)
                throw new AppExceptions.BadRequestException(
                    "Invalid event Id");

            var drivingEvent = await drivingEventRepository
                .GetDriverEventAsync(eventId, driverId)
                ?? throw new KeyNotFoundException(
                    "Driving event not found");

            var now = DateTime.UtcNow;
            var cutoff = now.AddDays(-7);

            if (drivingEvent.OccurredAt < cutoff)
                throw new AppExceptions.BadRequestException(
                    "Dispute period has expired");

            if (drivingEvent.OccurredAt > now)
                throw new AppExceptions.BadRequestException(
                    "Event time is in the future");

            if (drivingEvent.ReviewStatus != EventReviewStatus.New &&
                drivingEvent.ReviewStatus != EventReviewStatus.Reviewed)
                throw new AppExceptions.BadRequestException(
                    "This event cannot be disputed");

            var updated = await drivingEventRepository.DisputeAsync(
                eventId,
                driverId,
                dto.DisputeReason.Trim(),
                cutoff,
                now);

            if (!updated)
                throw new AppExceptions.BadRequestException(
                    "This event cannot be disputed");

            var disputedEvent = await drivingEventRepository
                .GetDriverEventAsync(eventId, driverId)
                ?? throw new KeyNotFoundException(
                    "Driving event not found");

            await notificationService.NotifyRoleAsync(
    "SafetyManager",
    "Driving event dispute",
    $"Driver #{driverId} disputed event #{eventId}.",
    $"/trips/{disputedEvent.TripId}");

            return disputedEvent.ToDto();
        }
        public Task<DrivingEventResponseDto> ReviewAsync(
    int eventId, int reviewerId)
        {
            return ChangeReviewStatusAsync(
                eventId,
                reviewerId,
                EventReviewStatus.New,
                EventReviewStatus.Reviewed,
                null);
        }

        public Task<DrivingEventResponseDto> AcceptAsync(
            int eventId, int reviewerId)
        {
            return ChangeReviewStatusAsync(
                eventId,
                reviewerId,
                EventReviewStatus.Disputed,
                EventReviewStatus.Accepted,
                null);
        }

        public async Task<DrivingEventResponseDto> DismissAsync(
            int eventId,
            int reviewerId,
            DismissDrivingEventDto dto)
        {
            await dismissValidator.ValidateAndThrowAsync(dto);

            return await ChangeReviewStatusAsync(
                eventId,
                reviewerId,
                EventReviewStatus.Disputed,
                EventReviewStatus.Dismissed,
                dto.ReviewNote.Trim());
        }
        private async Task<DrivingEventResponseDto>
    ChangeReviewStatusAsync(
        int eventId,
        int reviewerId,
        EventReviewStatus expectedStatus,
        EventReviewStatus newStatus,
        string? reviewNote)
        {
            if (eventId <= 0)
                throw new AppExceptions.BadRequestException(
                    "Invalid event Id");

            var (result, driverId) =
                await tripRepository.ExecuteInTransactionAsync(
                    async () =>
                    {
                        var drivingEvent = await drivingEventRepository
                            .GetByIdAsync(eventId)
                            ?? throw new KeyNotFoundException(
                                "Driving event not found");

                        var trip = drivingEvent.Trip
                            ?? throw new KeyNotFoundException(
                                "Trip not found");

                        if (drivingEvent.ReviewStatus != expectedStatus)
                            throw new AppExceptions.BadRequestException(
                                "Invalid event status transition");

                        var updated = await drivingEventRepository
                            .UpdateReviewStatusAsync(
                                eventId,
                                reviewerId,
                                expectedStatus,
                                newStatus,
                                reviewNote);

                        if (!updated)
                            throw new AppExceptions.BadRequestException(
                           "Invalid event status transition");
                        var updatedEvent = await drivingEventRepository
                            .GetByIdAsync(eventId)
                            ?? throw new KeyNotFoundException(
                                "Driving event not found");

                        return (updatedEvent.ToDto(), trip.DriverId);
                    });

            if (newStatus == EventReviewStatus.Accepted)
            {
                await notificationService.NotifyUserAsync(
                    driverId,
                    "Driving event accepted",
                    $"Event #{eventId} was accepted and remains in your score.",
                    $"/trips/{result.TripId}");
            }

            if (newStatus == EventReviewStatus.Dismissed)
            {
                backgroundJobs.Enqueue<RecalculateTripAndDriverJob>(
                    job => job.ExecuteAsync(result.TripId));

                await notificationService.NotifyUserAsync(
                    driverId,
                    "Driving event dismissed",
                    $"Event #{eventId} was dismissed and your score will be recalculated.",
                    $"/trips/{result.TripId}");
            }

            return result;
        }
    }
}