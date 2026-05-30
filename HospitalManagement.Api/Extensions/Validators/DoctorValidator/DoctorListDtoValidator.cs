using FluentValidation;
using HospitalManagement.Core.DTOs.DoctorDtos;

namespace HospitalManagement.Api.Extensions.Validators.DoctorValidator
{
    public class DoctorListDtoValidator : AbstractValidator<DoctorListDto>
    {
        public DoctorListDtoValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0);

            RuleFor(x => x.FullName)
                .NotEmpty();

            RuleFor(x => x.Department)
                .NotEmpty();

            RuleFor(x => x.PhoneNumber)
                .NotEmpty();

            RuleFor(x => x.Email)
                .EmailAddress();

            RuleFor(x => x.ConsultationFee)
                .GreaterThanOrEqualTo(0);
        }
    }
}
