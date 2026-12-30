using Microsoft.EntityFrameworkCore;
using SafeDrive.Core.Entities;
using SafeDrive.Core.Enums;
using SafeDrive.Core.Repository;
using SafeDrive.Infra.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace SafeDrive.Infra.Repository
{
    public class CoachingSessionRepository(AppDbContext context) : ICoachingSessionRepository
    {
        public async Task<User?> GetUserByIdAsync(int userId)
        {
            return await context.Users
                .AsNoTracking()
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Id == userId);
        }

        public async Task<List<DrivingEvent>> GetDriverEventsByIdsAsync(int driverId, IEnumerable<int> eventIds)
        {
            var distinctIds = eventIds.Distinct().ToList();

            return await context.DrivingEvents
                .AsNoTracking()
                .Include(e => e.Trip)
                .Where(e => distinctIds.Contains(e.Id) && e.Trip != null && e.Trip.DriverId == driverId)
                .ToListAsync();
        }

        public async Task<CoachingSession> CreateAsync(CoachingSession session)
        {
            context.CoachingSessions.Add(session);
            await context.SaveChangesAsync();

            return (await GetByIdWithDetailsAsync(session.Id))!;
        }

        // Tracked intentionally so RescheduleAsync (and FR-23 completion) can mutate and save the entity directly.
        public async Task<CoachingSession?> GetByIdWithDetailsAsync(int id)
        {
            return await context.CoachingSessions
                .Include(cs => cs.Driver)
                .Include(cs => cs.Manager)
                .Include(cs => cs.CoachingSessionEvents)
                    .ThenInclude(cse => cse.DrivingEvent)
                .FirstOrDefaultAsync(cs => cs.Id == id);
        }

        public async Task<(List<CoachingSession> Items, int TotalCount)> GetPagedWithDetailsAsync(
            int pageNumber,
            int pageSize,
            int? driverIdFilter = null,
            CoachingSessionStatus? status = null)
        {
            var query = context.CoachingSessions
                .AsNoTracking()
                .Include(cs => cs.Driver)
                .Include(cs => cs.Manager)
                .Include(cs => cs.CoachingSessionEvents)
                    .ThenInclude(cse => cse.DrivingEvent)
                .AsQueryable();

            if (driverIdFilter.HasValue)
            {
                query = query.Where(cs => cs.DriverId == driverIdFilter.Value);
            }

            if (status.HasValue)
                query = query.Where(cs => cs.Status == status.Value);
           
            var totalCount = await query.CountAsync();

            var items = await query
                .OrderByDescending(cs => cs.ScheduledAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }

        public async Task UpdateAsync(CoachingSession session)
        {
            await context.SaveChangesAsync();
        }

        public async Task<bool> HasScheduledConflictAsync(
            int driverId,
            int managerId,
            DateTime scheduledAtUtc,
            int? excludeSessionId = null)
        {
            return await context.CoachingSessions
                .AsNoTracking()
                .AnyAsync(cs =>
                    cs.Status == CoachingSessionStatus.Scheduled &&
                    cs.ScheduledAt == scheduledAtUtc &&
                    (cs.DriverId == driverId || cs.ManagerId == managerId) &&
                    (!excludeSessionId.HasValue || cs.Id != excludeSessionId.Value));
        }
    }
}
