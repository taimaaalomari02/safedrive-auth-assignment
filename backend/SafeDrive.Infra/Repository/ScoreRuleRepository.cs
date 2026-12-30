using SafeDrive.Core.Entities;
using SafeDrive.Core.Enums;
using SafeDrive.Core.Repository;
using SafeDrive.Infra.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace SafeDrive.Infra.Repository
{
    public class ScoreRuleRepository(AppDbContext db) : IScoreRuleRepository
    {
        public async Task<IReadOnlyList<ScoreRule>> GetAllAsync() =>
            await db.ScoreRules
                .AsNoTracking()
                .OrderBy(r => r.Id)
                .ToListAsync();

        public async Task<ScoreRule?> GetByIdAsync(int id) =>
            await db.ScoreRules.FirstOrDefaultAsync(r => r.Id == id);

        public async Task<bool> EventTypeExistsAsync(DrivingEventType eventType, int? excludeId = null) =>
            await db.ScoreRules.AnyAsync(r =>
                r.EventType == eventType &&
                (!excludeId.HasValue || r.Id != excludeId.Value));

        public async Task AddAsync(ScoreRule scoreRule)
        {
            await db.ScoreRules.AddAsync(scoreRule);
            await db.SaveChangesAsync();
        }

        public async Task UpdateAsync(ScoreRule scoreRule)
        {
            db.ScoreRules.Update(scoreRule);
            await db.SaveChangesAsync();
        }
    }
}
