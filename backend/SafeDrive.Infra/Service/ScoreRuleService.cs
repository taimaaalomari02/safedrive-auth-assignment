using SafeDrive.Core.DTOs;
using SafeDrive.Core.Repository;
using SafeDrive.Core.Service;
using SafeDrive.Core.Mappings;
using SafeDrive.Core.Exceptions;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace SafeDrive.Infra.Service
{
    public class ScoreRuleService(IScoreRuleRepository repository,
        IValidator<CreateScoreRuleDto> createValidator,
        IValidator<UpdateScoreRuleDto> updateValidator) : IScoreRuleService
    {
        public async Task<IReadOnlyList<ScoreRuleResponseDto>> GetAllAsync()
        {
            var rules = await repository.GetAllAsync();
            return rules.Select(r => r.ToDto()).ToList();
        }

        public async Task<ScoreRuleResponseDto> GetByIdAsync(int id)
        {
            var rule = await repository.GetByIdAsync(id)
                ?? throw new KeyNotFoundException($"Score rule with ID {id} was not found.");

            return rule.ToDto();
        }

        public async Task<ScoreRuleResponseDto> CreateAsync(CreateScoreRuleDto dto)
        {
            await createValidator.ValidateAndThrowAsync(dto);
            // Enforce one score rule per DrivingEventType (maps to 409 Conflict)
            if (await repository.EventTypeExistsAsync(dto.EventType))
                throw new AppExceptions.ConflictException($"A score rule for event type '{dto.EventType}' already exists.");

            var entity = dto.ToEntity();
            await repository.AddAsync(entity);
            return entity.ToDto();
        }

        public async Task<ScoreRuleResponseDto> UpdateAsync(int id, UpdateScoreRuleDto dto)
        {
            await updateValidator.ValidateAndThrowAsync(dto);

            var rule = await repository.GetByIdAsync(id)
                ?? throw new KeyNotFoundException($"Score rule with ID {id} was not found.");
            // Exclude the current rule ID so updating points/status on the same event type doesn't trigger a false conflict
            if (await repository.EventTypeExistsAsync(dto.EventType, excludeId: id))
                throw new AppExceptions.ConflictException($"A score rule for event type '{dto.EventType}' already exists.");

            rule.ApplyUpdate(dto);
            await repository.UpdateAsync(rule);
            return rule.ToDto();
        }
    }
}
