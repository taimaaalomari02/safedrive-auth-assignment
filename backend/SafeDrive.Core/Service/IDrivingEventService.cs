using SafeDrive.Core.DTOs;

namespace SafeDrive.Core.Service
{
    public interface IDrivingEventService
    {
        Task<DrivingEventResponseDto> CreateAsync(
            int driverId,
            CreateDrivingEventDto dto);

        Task<DrivingEventResponseDto> DisputeAsync(
            int driverId,
            int eventId,
            DisputeDrivingEventDto dto);

        Task<DrivingEventResponseDto> ReviewAsync(
            int eventId,
            int reviewerId);

        Task<DrivingEventResponseDto> AcceptAsync(
            int eventId,
            int reviewerId);

        Task<DrivingEventResponseDto> DismissAsync(
            int eventId,
            int reviewerId,
            DismissDrivingEventDto dto);
    }
}