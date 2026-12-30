using SafeDrive.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace SafeDrive.Core.Service
{
    public interface IScoreRuleService
    {
        Task<IReadOnlyList<ScoreRuleResponseDto>> GetAllAsync();
        Task<ScoreRuleResponseDto> GetByIdAsync(int id);
        Task<ScoreRuleResponseDto> CreateAsync(CreateScoreRuleDto dto);
        Task<ScoreRuleResponseDto> UpdateAsync(int id, UpdateScoreRuleDto dto);
    }
}
