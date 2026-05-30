using FluentValidation;
using HospitalManagement.Core.DTOs.DoctorDtos;

namespace HospitalManagement.Api.Extensions.Validators.DoctorValidator
{
    public class UpdateDoctorDtoValidator : AbstractValidator<UpdateDoctorDto>
    {
        public UpdateDoctorDtoValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0);

            RuleFor(x => x.DoctorCode)
                .NotEmpty()
                .MaximumLength(20);

            RuleFor(x => x.FullName)
                .NotEmpty()
                .MaximumLength(150);

            RuleFor(x => x.Specialization)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(x => x.Designation)
                .NotEmpty()
                .MaximumLength(50);

            RuleFor(x => x.Gender)
                .NotEmpty();

            RuleFor(x => x.PhoneNumber)
                .NotEmpty()
                .MaximumLength(20);

            RuleFor(x => x.Email)
                .NotEmpty()
                .EmailAddress()
                .MaximumLength(150);

            RuleFor(x => x.Address)
                .MaximumLength(300);

            RuleFor(x => x.Qualification)
                .MaximumLength(100);

            RuleFor(x => x.Department)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(x => x.ConsultationFee)
                .GreaterThanOrEqualTo(0);

            RuleFor(x => x.Salary)
                .GreaterThanOrEqualTo(0);

            RuleFor(x => x.ExperienceInYears)
                .GreaterThanOrEqualTo(0);

            RuleFor(x => x.JoiningDate)
                .NotEmpty();

            RuleFor(x => x.LicenseNumber)
                .MaximumLength(50);

            RuleFor(x => x.NationalId)
                .MaximumLength(50);
        }
    }
}
