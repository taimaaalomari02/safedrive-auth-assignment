using SafeDrive.Core.Entities;
using SafeDrive.Core.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace SafeDrive.Core.Repository
{
    public interface ICoachingSessionRepository
    {
        Task<User?> GetUserByIdAsync(int userId);
        Task<List<DrivingEvent>> GetDriverEventsByIdsAsync(int driverId, IEnumerable<int> eventIds);
        Task<CoachingSession> CreateAsync(CoachingSession session);
        Task<CoachingSession?> GetByIdWithDetailsAsync(int id);
        Task<(List<CoachingSession> Items, int TotalCount)> GetPagedWithDetailsAsync(
            int pageNumber,
            int pageSize,
            int? driverIdFilter = null,
            CoachingSessionStatus? status = null);
        Task UpdateAsync(CoachingSession session);
        Task<bool> HasScheduledConflictAsync(int driverId, int managerId, DateTime scheduledAtUtc, int? excludeSessionId = null);
    }
}
