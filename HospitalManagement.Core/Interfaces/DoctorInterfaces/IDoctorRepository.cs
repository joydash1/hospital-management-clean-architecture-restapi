using HospitalManagement.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace HospitalManagement.Core.Interfaces.DoctorInterfaces
{
    public interface IDoctorRepository
    {
        Task<List<Doctor>> GetAllAsync(CancellationToken cancellationToken = default);

        Task<Doctor?> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default
        );

        Task<Doctor?> GetByEmailAsync(
            string email,
            CancellationToken cancellationToken = default
        );

        Task<bool> ExistsAsync(
            int id,
            CancellationToken cancellationToken = default
        );

        Task<bool> EmailExistsAsync(
            string email,
            CancellationToken cancellationToken = default
        );

        Task AddAsync(
            Doctor doctor,
            CancellationToken cancellationToken = default
        );

        Task UpdateAsync(
            Doctor doctor,
            CancellationToken cancellationToken = default
        );

        Task DeleteAsync(
            int id,
            CancellationToken cancellationToken = default
        );

        Task<Doctor?> GetLastDoctorAsync(
            CancellationToken cancellationToken = default
        );
    }
}
