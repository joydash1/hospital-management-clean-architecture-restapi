using FluentValidation;
using HospitalManagement.Core.DTOs.AppUserDtos;

namespace HospitalManagement.Api.Extensions.Validators.AppUserValidators
{
    public class UpdateProfileValidator : AbstractValidator<UpdateProfileDto>
    {
        private static readonly string[] AllowedImageTypes = ["image/jpeg", "image/png", "image/webp"];
        private const long MaxImageSizeBytes = 2 * 1024 * 1024; // 2 MB

        public UpdateProfileValidator()
        {
            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage("Full name is required")
                .MaximumLength(100).WithMessage("Full name max 100 characters")
                .Matches(@"^[a-zA-Z\s]+$").WithMessage("Full name only letters allowed");

            RuleFor(x => x.PhoneNumber)
                .NotEmpty().WithMessage("Phone number is required")
                .Matches(@"^\+?[0-9]{10,15}$").WithMessage("Invalid phone number");

            // ProfileImage is optional — only validate if provided
            When(x => x.ProfileImage is not null, () =>
            {
                RuleFor(x => x.ProfileImage!.Length)
                    .LessThanOrEqualTo(MaxImageSizeBytes)
                    .WithMessage("Image must be 2 MB or less");

                RuleFor(x => x.ProfileImage!.ContentType)
                    .Must(ct => AllowedImageTypes.Contains(ct))
                    .WithMessage("Only JPEG, PNG, or WebP images are allowed");
            });
        }
    }
}
