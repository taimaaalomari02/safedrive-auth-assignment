using SafeDrive.Core.DTOs;
using SafeDrive.Core.DTOs.Common;
using SafeDrive.Core.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace SafeDrive.Core.Service
{
    public interface ICoachingSessionService
    {
        Task<CoachingSessionResponseDto> ScheduleAsync(int managerId, CreateCoachingSessionDto dto);
        Task<CoachingSessionResponseDto> RescheduleAsync(int sessionId, RescheduleCoachingSessionDto dto);
        Task<CoachingSessionResponseDto> CompleteAsync(int sessionId, CompleteCoachingSessionDto dto);
        Task<CoachingSessionResponseDto> MarkMissedAsync(int sessionId);
        Task<CoachingSessionResponseDto> GetByIdAsync(int sessionId, int requesterId, string requesterRole);
        Task<PagedResponseDto<CoachingSessionResponseDto>> GetAllAsync(
            int pageNumber,
            int pageSize,
            int requesterId,
            string requesterRole,
            int? driverId = null,
            CoachingSessionStatus? status = null);
    }
}
