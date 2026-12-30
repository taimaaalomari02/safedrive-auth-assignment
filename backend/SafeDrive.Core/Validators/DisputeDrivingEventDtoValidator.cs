using FluentValidation;
using SafeDrive.Core.DTOs;

namespace SafeDrive.Core.Validators
{
    public class DisputeDrivingEventDtoValidator
        : AbstractValidator<DisputeDrivingEventDto>
    {
        public DisputeDrivingEventDtoValidator()
        {
            RuleFor(x => x.DisputeReason)
                .NotEmpty()
                .WithMessage("Dispute reason is required")
                .MaximumLength(500)
                .WithMessage("Dispute reason cannot exceed 500 characters");
        }
    }
}