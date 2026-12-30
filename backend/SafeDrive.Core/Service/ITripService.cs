using SafeDrive.Core.DTOs;
using SafeDrive.Core.DTOs.Common;
namespace SafeDrive.Core.Service
{
    public interface ITripService
    {
        Task<TripResponseDto> StartTripAsync(
            int driverId, StartTripDto dto);
        Task<TripResponseDto> EndTripAsync(
    int driverId,
    int tripId,
    EndTripDto dto);
        Task<PagedResponseDto<TripResponseDto>> GetTripsAsync(
    int pageNumber,
    int pageSize,
    int? driverId,
    int? vehicleId,
    DateOnly? fromDate,
    DateOnly? toDate,
    decimal? minScore,
    decimal? maxScore,
    string? sortBy,
    bool sortDescending);
        Task<TripDetailsResponseDto> GetTripDetailsAsync(
    int tripId, int? driverId);
    }
}