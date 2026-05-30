using FluentValidation;
using HospitalManagement.Core.DTOs.AppUserDtos;

namespace HospitalManagement.Api.Extensions.Validators.AppUserValidators
{
    public class ChangePasswordValidator : AbstractValidator<ChangePasswordDto>
    {
        public ChangePasswordValidator()
        {
            RuleFor(x => x.CurrentPassword)
               .NotEmpty().WithMessage("Current password is required");

            RuleFor(x => x.NewPassword)
                .NotEmpty().WithMessage("New password is required")
                .MinimumLength(8).WithMessage("Password min 8 characters")
                .Matches(@"[A-Z]").WithMessage("Password must have at least one uppercase letter")
                .Matches(@"[a-z]").WithMessage("Password must have at least one lowercase letter")
                .Matches(@"[0-9]").WithMessage("Password must have at least one number")
                .Matches(@"[^a-zA-Z0-9]").WithMessage("Password must have at least one special character")
                .NotEqual(x => x.CurrentPassword).WithMessage("New password must be different from current password");

            RuleFor(x => x.ConfirmNewPassword)
                .NotEmpty().WithMessage("Confirm password is required")
                .Equal(x => x.NewPassword).WithMessage("Passwords do not match");
        }
    }
}
