using SafeDrive.Core.DTOs;
using SafeDrive.Core.Entities;

namespace SafeDrive.Core.Mappings
{
    public static class TripMappings
    {
        public static TripResponseDto ToDto(this Trip trip)
        {
            return new TripResponseDto(
                trip.Id,
                trip.Driver?.FullName ?? string.Empty,
                trip.Vehicle?.PlateNumber ?? string.Empty,
                trip.StartedAt,
                trip.EndedAt,
                trip.DistanceKm,
                trip.Score,
                trip.Status
            );
        }

        public static Trip ToEntity(this StartTripDto dto)
        {
            return new Trip
            {
                VehicleId = dto.VehicleId
            };
        }
        public static TripDetailsResponseDto ToDetailsDto(
    this Trip trip)
        {
            return new TripDetailsResponseDto(
                trip.Id,
                trip.Driver?.FullName ?? string.Empty,
                trip.Vehicle?.PlateNumber ?? string.Empty,
                trip.StartedAt,
                trip.EndedAt,
                trip.DistanceKm,
                trip.Score,
                trip.Status,
                trip.DrivingEvents
                    .OrderBy(e => e.OccurredAt)
                    .ThenBy(e => e.Id)
                    .Select(e => e.ToDto())
                    .ToList()
            );
        }
    }
}