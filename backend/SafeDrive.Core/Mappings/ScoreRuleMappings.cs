using SafeDrive.Core.DTOs;
using SafeDrive.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SafeDrive.Core.Mappings
{
    public static class ScoreRuleMappings
    {
        public static ScoreRuleResponseDto ToDto(this ScoreRule rule) =>
            new(rule.Id, rule.EventType, rule.PenaltyPoints, rule.IsActive);

        public static ScoreRule ToEntity(this CreateScoreRuleDto dto) =>
            new()
            {
                EventType = dto.EventType,
                PenaltyPoints = dto.PenaltyPoints,
                IsActive = true
            };

        public static void ApplyUpdate(this ScoreRule rule, UpdateScoreRuleDto dto)
        {
            rule.EventType = dto.EventType;
            rule.PenaltyPoints = dto.PenaltyPoints;
            rule.IsActive = dto.IsActive;
        }
    }
}
