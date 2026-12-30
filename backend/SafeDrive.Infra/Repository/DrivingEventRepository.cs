using Microsoft.EntityFrameworkCore;
using SafeDrive.Core.Entities;
using SafeDrive.Core.Enums;
using SafeDrive.Core.Repository;
using SafeDrive.Infra.Data;

namespace SafeDrive.Infra.Repository
{
    public class DrivingEventRepository(AppDbContext db)
        : IDrivingEventRepository
    {
        public async Task<Trip?> GetDriverTripAsync(
            int tripId, int driverId)
        {
            return await db.Trips
                .Include(t => t.Driver)
                .FirstOrDefaultAsync(t =>
                t.Id == tripId &&
                t.DriverId == driverId);
        }

        public async Task<DrivingEvent> CreateAsync(
            DrivingEvent drivingEvent)
        {
            await db.DrivingEvents.AddAsync(drivingEvent);
            await db.SaveChangesAsync();

            return drivingEvent;
        }
        public async Task<DrivingEvent?> GetDriverEventAsync(
int eventId, int driverId)
        {
            return await db.DrivingEvents
                .AsNoTracking()
                .Include(e => e.ReviewedBy)
                .FirstOrDefaultAsync(e =>
                    e.Id == eventId &&
                    e.Trip != null &&
                    e.Trip.DriverId == driverId);
        }

        public async Task<bool> DisputeAsync(
            int eventId,
            int driverId,
            string reason,
            DateTime cutoff,
            DateTime now)
        {
            var affectedRows = await db.DrivingEvents
                .Where(e =>
                    e.Id == eventId &&
                    e.Trip != null &&
                    e.Trip.DriverId == driverId &&
                    e.OccurredAt >= cutoff &&
                    e.OccurredAt <= now &&
                    (e.ReviewStatus == EventReviewStatus.New ||
                     e.ReviewStatus == EventReviewStatus.Reviewed))
                .ExecuteUpdateAsync(s => s
                    .SetProperty(e => e.DisputeReason, reason)
                    .SetProperty(e => e.ReviewStatus,
                        EventReviewStatus.Disputed));

            return affectedRows == 1;
        }
        public async Task<DrivingEvent?> GetByIdAsync(
     int eventId)
        {
            return await db.DrivingEvents
                .AsNoTracking()
                .Include(e => e.Trip)
                .Include(e => e.ReviewedBy)
                .FirstOrDefaultAsync(e => e.Id == eventId);
        }

        public async Task<bool> UpdateReviewStatusAsync(
            int eventId,
            int reviewerId,
            EventReviewStatus expectedStatus,
            EventReviewStatus newStatus,
            string? reviewNote)
        {
            var affectedRows = await db.DrivingEvents
                .Where(e =>
                    e.Id == eventId &&
                    e.ReviewStatus == expectedStatus)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(e => e.ReviewStatus, newStatus)
                    .SetProperty(e => e.ReviewedById, (int?)reviewerId)
                    .SetProperty(e => e.ReviewNote, reviewNote));

            return affectedRows == 1;
        }
    }

}