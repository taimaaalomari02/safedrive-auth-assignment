using FluentValidation;
using SafeDrive.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace SafeDrive.Core.Validators
{
    public class CreateVehicleDtoValidators : AbstractValidator<CreateVehicleDto>
    {
        public CreateVehicleDtoValidators()
        {
            RuleFor(x => x.PlateNumber)
                .NotEmpty().WithMessage("Plate number is required.")
                .MaximumLength(20).WithMessage("Plate number must not exceed 20 characters.");

            RuleFor(x => x.Model)
                .NotEmpty().WithMessage("Vehicle model is required.")
                .MaximumLength(100).WithMessage("Vehicle model must not exceed 100 characters.");

            RuleFor(x => x.Type)
                .IsInEnum().WithMessage("Vehicle type must be Van, Truck, or Car.");

            RuleFor(x => x.Year)
                .InclusiveBetween(1990, DateTime.UtcNow.Year + 1) // Allows current and upcoming next-model-year vehicles
                .WithMessage($"Vehicle year must be between 1990 and {DateTime.UtcNow.Year + 1}.");

            RuleFor(x => x.PhotoUrl)
                .MaximumLength(500)
                .When(x => !string.IsNullOrWhiteSpace(x.PhotoUrl));
        }
    }

    public class UpdateVehicleDtoValidators : AbstractValidator<UpdateVehicleDto>
    {
        public UpdateVehicleDtoValidators()
        {
            RuleFor(x => x.PlateNumber)
                .NotEmpty().WithMessage("Plate number is required.")
                .MaximumLength(20).WithMessage("Plate number must not exceed 20 characters.");

            RuleFor(x => x.Model)
                .NotEmpty().WithMessage("Vehicle model is required.")
                .MaximumLength(100).WithMessage("Vehicle model must not exceed 100 characters.");

            RuleFor(x => x.Type)
                .IsInEnum().WithMessage("Vehicle type must be Van, Truck, or Car.");

            RuleFor(x => x.Year)
                .InclusiveBetween(1990, DateTime.UtcNow.Year + 1)
                .WithMessage($"Vehicle year must be between 1990 and {DateTime.UtcNow.Year + 1}.");

            RuleFor(x => x.PhotoUrl)
                .MaximumLength(500)
                .When(x => !string.IsNullOrWhiteSpace(x.PhotoUrl));
        }
    }
}
