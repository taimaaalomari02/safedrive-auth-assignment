using SafeDrive.Core.Entities;
using SafeDrive.Core.Enums;

namespace SafeDrive.Core.Repository
{
    public interface IDrivingEventRepository
    {
        Task<Trip?> GetDriverTripAsync(int tripId, int driverId);

        Task<DrivingEvent> CreateAsync(DrivingEvent drivingEvent);
        Task<DrivingEvent?> GetDriverEventAsync(
    int eventId, int driverId);

        Task<bool> DisputeAsync(
            int eventId,
            int driverId,
            string reason,
            DateTime cutoff,
            DateTime now);
        Task<DrivingEvent?> GetByIdAsync(int eventId);

        Task<bool> UpdateReviewStatusAsync(
            int eventId,
            int reviewerId,
            EventReviewStatus expectedStatus,
            EventReviewStatus newStatus,
            string? reviewNote);
    }
}