using SafeDrive.Core.Entities;
using SafeDrive.Core.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace SafeDrive.Core.Repository
{
    public interface IScoreRuleRepository
    {
        Task<IReadOnlyList<ScoreRule>> GetAllAsync();
        Task<ScoreRule?> GetByIdAsync(int id);
        Task<bool> EventTypeExistsAsync(DrivingEventType eventType, int? excludeId = null);
        Task AddAsync(ScoreRule scoreRule);
        Task UpdateAsync(ScoreRule scoreRule);
    }
}
