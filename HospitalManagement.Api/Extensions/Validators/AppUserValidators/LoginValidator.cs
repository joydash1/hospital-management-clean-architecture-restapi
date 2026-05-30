using FluentValidation;
using HospitalManagement.Core.DTOs.AppUserDtos;

namespace HospitalManagement.Api.Extensions.Validators.AppUserValidators
{
    public class LoginValidator : AbstractValidator<LoginDto>
    {
        public LoginValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required")
                .EmailAddress().WithMessage("Invalid email format");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Password is required")
                .MinimumLength(8).WithMessage("Password min 8 characters");
        }
    }
}
