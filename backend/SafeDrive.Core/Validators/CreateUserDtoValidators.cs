using FluentValidation;
using SafeDrive.Core.DTOs;

namespace SafeDrive.Core.Validators
{
    public class CreateUserDtoValidators : AbstractValidator<CreateUserDto>
    {
        public CreateUserDtoValidators()
        {
            RuleFor(x => x.FullName)
                   .NotEmpty().WithMessage("Full name is required")
                   .MaximumLength(150).WithMessage("Full name must be at less than or equal 150 characters.");

            RuleFor(x => x.Email)
                    .NotEmpty().WithMessage("Email is required")
                    .EmailAddress().WithMessage("Please enter a valid email address")
                    .MaximumLength(150);

            RuleFor(x => x.PhoneNumber)
                    .NotEmpty().WithMessage("Phone number is required")
                    .MaximumLength(30);

            RuleFor(x => x.Password)
                    .NotEmpty().WithMessage("Password is required")
                    .MinimumLength(8).WithMessage("Password must be at least 8 characters");

            RuleFor(x => x.RoleId)
                    .GreaterThan(0).WithMessage("A valid role is required");

            RuleFor(x => x.LicenceNumber)
                    .MaximumLength(50) 
                    .When(x => !string.IsNullOrWhiteSpace(x.LicenceNumber));
        }
       
    }
}
