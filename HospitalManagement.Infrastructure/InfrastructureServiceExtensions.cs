using HospitalManagement.Core.Interfaces;
using HospitalManagement.Core.Interfaces.AppUserInterfaces;
using HospitalManagement.Core.Interfaces.DoctorInterfaces;
using HospitalManagement.Core.Interfaces.GlobalInterfaces;
using HospitalManagement.Core.Services.AppUserServices;
using HospitalManagement.Core.Services.DoctorServices;
using HospitalManagement.Core.Services.GlobalServices;
using HospitalManagement.Infrastructure.Data;
using HospitalManagement.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace HospitalManagement.Infrastructure
{
    public static class InfrastructureServiceExtensions
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            // ✅ DbContext
            services.AddDbContext<HospitalManagentDbContext>(options =>
                options.UseSqlServer(
                    configuration.GetConnectionString("DefaultConnection")));

            // ✅ Unit of Work
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            // ✅ Repository
            services.AddScoped<IApplicationUserRepository, ApplicationUserRepository>();
            services.AddScoped<IDoctorRepository, DoctorRepository>();

            // ✅ Services
            services.AddScoped<IApplicationUserService, ApplicationUserService>();
            services.AddScoped<IDoctorService, DoctorService>();
            services.AddScoped<IPasswordService, PasswordService>();
            services.AddScoped<IFileService, FileService>();
            services.AddScoped<IJwtService, JwtService>();
            services.AddScoped<ICurrentUserService, CurrentUserService>();

            return services;
        }
    }
}
