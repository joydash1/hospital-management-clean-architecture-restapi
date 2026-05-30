using HospitalManagement.Core.Entities;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Text;

namespace HospitalManagement.Core.Interfaces.AppUserInterfaces
{
    public interface IApplicationUserRepository
    {
        Task<List<ApplicationUser>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<ApplicationUser?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<ApplicationUser?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
        Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default);
        Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken = default);
        Task AddAsync(ApplicationUser user, CancellationToken cancellationToken = default);
        Task UpdateAsync(ApplicationUser user, CancellationToken cancellationToken = default);
        Task DeleteAsync(int id, CancellationToken cancellationToken = default);

        Task<ApplicationUser?> GetLastUserAsync(CancellationToken cancellationToken);
    }
}
