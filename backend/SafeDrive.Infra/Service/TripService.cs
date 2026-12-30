using FluentValidation;
using SafeDrive.Core.DTOs;
using SafeDrive.Core.Enums;
using SafeDrive.Core.Exceptions;
using SafeDrive.Core.Mappings;
using SafeDrive.Core.Repository;
using SafeDrive.Core.Service;
using SafeDrive.Core.DTOs.Common;

namespace SafeDrive.Infra.Service
{
    public class TripService(
       ITripRepository tripRepository,
       IValidator<StartTripDto> validator,
       IValidator<EndTripDto> endTripValidator,
       IScoringService scoringService,
       IHighRiskNotifier highRiskNotifier) : ITripService
    {
        public async Task<TripResponseDto> StartTripAsync(
            int driverId, StartTripDto dto)
        {
            await validator.ValidateAndThrowAsync(dto);

            var hasActiveTrip =
                await tripRepository.HasActiveTripAsync(driverId);

            if (hasActiveTrip)
                throw new AppExceptions.ConflictException(
                    "Driver already has a trip in progress");

            var vehicleExists =
                await tripRepository.VehicleExistsAsync(dto.VehicleId);

            if (!vehicleExists)
                throw new KeyNotFoundException(
                    $"Vehicle with Id {dto.VehicleId} does not exist");

            var trip = dto.ToEntity();

            trip.DriverId = driverId;
            trip.StartedAt = DateTime.UtcNow;
            trip.Status = TripStatus.InProgress;

            var createdTrip =
                await tripRepository.StartTripAsync(trip);

            return createdTrip.ToDto();
        }

        public async Task<TripResponseDto> EndTripAsync(
            int driverId,
            int tripId,
            EndTripDto dto)
        {
            await endTripValidator.ValidateAndThrowAsync(dto);

            if (tripId <= 0)
                throw new AppExceptions.BadRequestException(
                    "Invalid trip Id");

            return await tripRepository.ExecuteInTransactionAsync(
                async () =>
                {
                    var trip = await tripRepository
                        .GetDriverTripAsync(tripId, driverId);

                    if (trip is null)
                        throw new KeyNotFoundException(
                            "Trip not found");

                    if (trip.Status != TripStatus.InProgress)
                        throw new AppExceptions.ConflictException(
                            "Trip is not in progress");

                    var completed = await tripRepository.CompleteTripAsync(
                        tripId,
                        driverId,
                        dto.DistanceKm,
                        DateTime.UtcNow);

                    if (!completed)
                        throw new AppExceptions.ConflictException(
                            "Trip is not in progress");

                    var scoreResult = await scoringService
                        .RecalculateTripAndDriverAsync(tripId);

                    if (scoreResult.BecameHigh)
                    {
                        await highRiskNotifier.NotifyHighRiskDriversAsync([driverId]);
                    }

                    var completedTrip = await tripRepository
                        .GetDriverTripAsync(tripId, driverId)
                        ?? throw new KeyNotFoundException(
                            "Trip not found");

                    return completedTrip.ToDto();
                });
        }

        public async Task<PagedResponseDto<TripResponseDto>> GetTripsAsync(
            int pageNumber,
            int pageSize,
            int? driverId,
            int? vehicleId,
            DateOnly? fromDate,
            DateOnly? toDate,
            decimal? minScore,
            decimal? maxScore,
            string? sortBy,
            bool sortDescending)
        {
            if (driverId is <= 0 || vehicleId is <= 0)
                throw new AppExceptions.BadRequestException(
                    "Invalid driver or vehicle Id");

            if (fromDate.HasValue && toDate.HasValue &&
                fromDate.Value > toDate.Value)
                throw new AppExceptions.BadRequestException(
                    "Invalid date range");

            if (minScore is < 0 or > 100 ||
                maxScore is < 0 or > 100)
                throw new AppExceptions.BadRequestException(
                    "Score must be between 0 and 100");

            if (minScore.HasValue && maxScore.HasValue &&
                minScore.Value > maxScore.Value)
                throw new AppExceptions.BadRequestException(
                    "Invalid score range");

            var safePage = Math.Max(1, pageNumber);
            var safeSize = Math.Clamp(pageSize, 1, 100);

            var (items, totalCount) =
                await tripRepository.GetPagedAsync(
                    safePage,
                    safeSize,
                    driverId,
                    vehicleId,
                    fromDate,
                    toDate,
                    minScore,
                    maxScore,
                    sortBy,
                    sortDescending);

            var dtos = items
                .Select(t => t.ToDto())
                .ToList();

            var totalPages = (int)Math.Ceiling(
                totalCount / (double)safeSize);

            return new PagedResponseDto<TripResponseDto>(
                dtos,
                safePage,
                safeSize,
                totalCount,
                totalPages);
        }
        public async Task<TripDetailsResponseDto>
    GetTripDetailsAsync(int tripId, int? driverId)
        {
            if (tripId <= 0)
                throw new AppExceptions.BadRequestException(
                    "Invalid trip Id");

            var trip = await tripRepository
                .GetTripDetailsAsync(tripId, driverId)
                ?? throw new KeyNotFoundException(
                    "Trip not found");

            return trip.ToDetailsDto();
        }
    }
}
