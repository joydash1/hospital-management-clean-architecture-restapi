using FluentValidation;
using HospitalManagement.Core.DTOs.AppUserDtos;

namespace HospitalManagement.Api.Extensions.Validators.AppUserValidators
{
    public class RefreshTokenValidator  : AbstractValidator<RefreshTokenDto>
    {
        public RefreshTokenValidator()
        {
            RuleFor(x => x.AccessToken)
            .NotEmpty().WithMessage("Access Token is required");

            RuleFor(x => x.RefreshToken)
                .NotEmpty().WithMessage("Refresh Token is required");
        }
    }
}
