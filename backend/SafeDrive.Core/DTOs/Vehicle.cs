using SafeDrive.Core.Enums;

namespace SafeDrive.Core.DTOs
{
    public record CreateVehicleDto(string PlateNumber, string Model, VehicleType Type, int Year, string? PhotoUrl);
    public record UpdateVehicleDto(string PlateNumber, string Model, VehicleType Type, int Year, string? PhotoUrl);
    public record VehicleResponseDto(int Id, string PlateNumber, string Model, VehicleType Type, int Year, string? PhotoUrl);
    public record VehicleTripResponseDto(int Id, DateTime StartedAt, DateTime? EndedAt, decimal? DistanceKm);
}
