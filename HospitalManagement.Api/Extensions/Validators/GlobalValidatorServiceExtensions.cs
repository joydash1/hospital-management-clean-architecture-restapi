using FluentValidation;
using HospitalManagement.Api.Extensions.Validators.AppUserValidators;

namespace HospitalManagement.Api.Extensions.Validators
{
    public static class GlobalValidatorServiceExtensions
    {
        public static IServiceCollection AddGlobalValidators(this IServiceCollection services)
        {
            // AppUser Validators
            services.AddValidatorsFromAssemblyContaining<RegisterValidator>();

            return services;
        }
    }
}
