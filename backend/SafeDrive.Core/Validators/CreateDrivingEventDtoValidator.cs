using FluentValidation;
using SafeDrive.Core.DTOs;

namespace SafeDrive.Core.Validators
{
    public class CreateDrivingEventDtoValidator
        : AbstractValidator<CreateDrivingEventDto>
    {
        public CreateDrivingEventDtoValidator()
        {
            RuleFor(x => x.TripId)
                .GreaterThan(0)
                .WithMessage("A valid trip is required");

            RuleFor(x => x.Type)
                .IsInEnum()
                .WithMessage("Invalid event type");

            RuleFor(x => x.Severity)
                .IsInEnum()
                .WithMessage("Invalid event severity");

            RuleFor(x => x.SpeedKmh)
                .InclusiveBetween(0m, 9999.99m)
                .WithMessage("Invalid speed");

            RuleFor(x => x.Latitude)
                .InclusiveBetween(-90, 90)
                .WithMessage("Invalid latitude");

            RuleFor(x => x.Longitude)
                .InclusiveBetween(-180, 180)
                .WithMessage("Invalid longitude");

            RuleFor(x => x.OccurredAt)
                .NotEmpty()
                .WithMessage("Event time is required");
        }
    }
}