using SafeDrive.Core.Enums;

namespace SafeDrive.Core.DTOs
{
    public record StartTripDto(int VehicleId);

    public record EndTripDto(decimal DistanceKm);

    public record TripResponseDto(
        int Id,
        string DriverName,
        string VehiclePlateNumber,
        DateTime StartedAt,
        DateTime? EndedAt,
        decimal? DistanceKm,
        decimal? Score,
        TripStatus Status
    );

    public record TripDetailsResponseDto(
        int Id,
        string DriverName,
        string VehiclePlateNumber,
        DateTime StartedAt,
        DateTime? EndedAt,
        decimal? DistanceKm,
        decimal? Score,
        TripStatus Status,
        List<DrivingEventResponseDto> Events);
}
