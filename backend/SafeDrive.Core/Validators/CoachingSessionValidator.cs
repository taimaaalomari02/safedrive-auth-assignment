using FluentValidation;
using SafeDrive.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace SafeDrive.Core.Validators
{
    public class CreateCoachingSessionDtoValidator : AbstractValidator<CreateCoachingSessionDto>
    {
        public CreateCoachingSessionDtoValidator()
        {
            RuleFor(x => x.DriverId)
                .GreaterThan(0)
                .WithMessage("DriverId must be a valid positive ID.");

            RuleFor(x => x.Topic)
                .NotEmpty().WithMessage("Topic is required.")
                .MaximumLength(200).WithMessage("Topic must not exceed 200 characters.");

            RuleFor(x => x.ScheduledAt)
                .NotEmpty().WithMessage("ScheduledAt is required.")
                .Must(d => d.Kind != DateTimeKind.Unspecified)
                .WithMessage("ScheduledAt must include a timezone offset (UTC recommended).")
                .Must(d => d.ToUniversalTime() > DateTime.UtcNow)
                .WithMessage("ScheduledAt must be in the future.");

            RuleFor(x => x.EventIds)
                .NotEmpty().WithMessage("At least one driving event must be linked to the coaching session.")
                .Must(ids => ids.All(id => id > 0))
                .WithMessage("All EventIds must be valid positive IDs.");
        }
    }

    public class RescheduleCoachingSessionDtoValidator : AbstractValidator<RescheduleCoachingSessionDto>
    {
        public RescheduleCoachingSessionDtoValidator()
        {
            RuleFor(x => x.ScheduledAt)
                .NotEmpty().WithMessage("ScheduledAt is required.")
                .Must(d => d.Kind != DateTimeKind.Unspecified)
                .WithMessage("ScheduledAt must include a timezone offset (UTC recommended).")
                .Must(d => d.ToUniversalTime() > DateTime.UtcNow)
                .WithMessage("New ScheduledAt must be in the future.");
        }
    }
    public class CompleteCoachingSessionDtoValidator : AbstractValidator<CompleteCoachingSessionDto>
    {
        public CompleteCoachingSessionDtoValidator()
        {
            RuleFor(x => x.Notes)
                .NotEmpty().WithMessage("Notes are required when completing a coaching session.")
                .MaximumLength(1000).WithMessage("Notes must not exceed 1000 characters.");
        }
    }
}
