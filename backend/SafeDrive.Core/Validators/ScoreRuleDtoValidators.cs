using FluentValidation;
using SafeDrive.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace SafeDrive.Core.Validators
{
    public class CreateScoreRuleDtoValidator : AbstractValidator<CreateScoreRuleDto>
    {
        public CreateScoreRuleDtoValidator()
        {
            RuleFor(x => x.EventType)
                .IsInEnum().WithMessage("Invalid driving event type.");

            RuleFor(x => x.PenaltyPoints)
                .GreaterThan(0).WithMessage("Penalty points must be greater than 0.")
                .LessThanOrEqualTo(100).WithMessage("Penalty points cannot exceed 100.");
        }
    }

    public class UpdateScoreRuleDtoValidator : AbstractValidator<UpdateScoreRuleDto>
    {
        public UpdateScoreRuleDtoValidator()
        {
            RuleFor(x => x.EventType)
                .IsInEnum().WithMessage("Invalid driving event type.");

            RuleFor(x => x.PenaltyPoints)
                .GreaterThan(0).WithMessage("Penalty points must be greater than 0.")
                .LessThanOrEqualTo(100).WithMessage("Penalty points cannot exceed 100.");
        }
    }
}
