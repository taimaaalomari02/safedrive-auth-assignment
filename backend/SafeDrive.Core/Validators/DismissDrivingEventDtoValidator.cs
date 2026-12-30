using FluentValidation;
using SafeDrive.Core.DTOs;

namespace SafeDrive.Core.Validators
{
    public class DismissDrivingEventDtoValidator
        : AbstractValidator<DismissDrivingEventDto>
    {
        public DismissDrivingEventDtoValidator()
        {
            RuleFor(x => x.ReviewNote)
                .NotEmpty()
                .WithMessage("Review note is required")
                .MaximumLength(500)
                .WithMessage("Review note cannot exceed 500 characters");
        }
    }
}