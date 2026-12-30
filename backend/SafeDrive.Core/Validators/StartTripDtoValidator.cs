using FluentValidation;
using SafeDrive.Core.DTOs;

namespace SafeDrive.Core.Validators
{
    public class StartTripDtoValidator : AbstractValidator<StartTripDto>
    {
        public StartTripDtoValidator()
        {
            RuleFor(x => x.VehicleId)
                .GreaterThan(0)
                .WithMessage("A valid vehicle is required");
        }
    }
}