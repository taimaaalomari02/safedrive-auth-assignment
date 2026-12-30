using FluentValidation;
using SafeDrive.Core.DTOs;

namespace SafeDrive.Core.Validators
{
    public class EndTripDtoValidator
        : AbstractValidator<EndTripDto>
    {
        public EndTripDtoValidator()
        {
            RuleFor(x => x.DistanceKm)
                .GreaterThan(0)
                .LessThanOrEqualTo(99999999.99m)
                .Must(distance =>
                    decimal.Round(distance, 2) == distance)
                .WithMessage("Distance must have at most two decimal places");
        }
    }
}