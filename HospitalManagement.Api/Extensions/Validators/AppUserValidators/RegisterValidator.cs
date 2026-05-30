using FluentValidation;
using HospitalManagement.Core.DTOs.AppUserDtos;

namespace HospitalManagement.Api.Extensions.Validators.AppUserValidators
{
    public class RegisterValidator : AbstractValidator<RegisterDto>
    {
        public RegisterValidator()
        {
            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage("Full name is required")
                .MaximumLength(100).WithMessage("Full name max 100 characters")
                .Matches(@"^[a-zA-Z\s]+$").WithMessage("Full name only letters allowed");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required")
                .EmailAddress().WithMessage("Invalid email format");

            RuleFor(x => x.PhoneNumber)
                .NotEmpty().WithMessage("Phone number is required")
                .Matches(@"^\+?[0-9]{10,15}$").WithMessage("Invalid phone number");

            RuleFor(x => x.Gender)
                .NotEmpty().WithMessage("Gender is required")
                .IsInEnum().WithMessage("Invalid gender");
           
            //RuleFor(x => x.Role)
            //    .NotEmpty().WithMessage("Role is required")
            //    .IsInEnum().WithMessage("Invalid role");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Password is required")
                .MinimumLength(8).WithMessage("Password min 8 characters")
                .Matches(@"[A-Z]").WithMessage("Password must have at least one uppercase letter")
                .Matches(@"[a-z]").WithMessage("Password must have at least one lowercase letter")
                .Matches(@"[0-9]").WithMessage("Password must have at least one number")
                .Matches(@"[^a-zA-Z0-9]").WithMessage("Password must have at least one special character");

            RuleFor(x => x.ConfirmPassword)
                .NotEmpty().WithMessage("Confirm password is required")
                .Equal(x => x.Password).WithMessage("Passwords do not match");
        }
    }
}
