using FluentValidation;
using HospitalManagement.Core.DTOs.DoctorDtos;

namespace HospitalManagement.Api.Extensions.Validators.DoctorValidator
{
    public class DoctorDetailsDtoValidator : AbstractValidator<DoctorDetailsDto>
    {
        public DoctorDetailsDtoValidator()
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
                .NotEmpty();

            RuleFor(x => x.Department)
                .NotEmpty();

            RuleFor(x => x.PhoneNumber)
                .NotEmpty();

            RuleFor(x => x.Email)
                .EmailAddress();

            RuleFor(x => x.ConsultationFee)
                .GreaterThanOrEqualTo(0);

            RuleFor(x => x.Salary)
                .GreaterThanOrEqualTo(0);

            RuleFor(x => x.ExperienceInYears)
                .GreaterThanOrEqualTo(0);
        }
    }
}
