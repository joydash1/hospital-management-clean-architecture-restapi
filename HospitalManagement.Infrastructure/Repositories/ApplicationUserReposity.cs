using HospitalManagement.Core.Entities;
using HospitalManagement.Core.Interfaces.AppUserInterfaces;
using HospitalManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace HospitalManagement.Infrastructure.Repositories
{
    public class ApplicationUserRepository : IApplicationUserRepository
    {
        private readonly HospitalManagentDbContext _context;

        public ApplicationUserRepository(HospitalManagentDbContext context)
        {
            _context = context;
        }

        public async Task<List<ApplicationUser>> GetAllAsync(
            CancellationToken cancellationToken = default)
            => await _context.ApplicationUsers
                .Where(u => u.IsActive)
                .AsNoTracking()
                .ToListAsync(cancellationToken);

        public async Task<ApplicationUser?> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default)
            => await _context.ApplicationUsers
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

        public async Task<ApplicationUser?> GetByEmailAsync(
            string email,
            CancellationToken cancellationToken = default)
            => await _context.ApplicationUsers
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Email == email, cancellationToken);

        public async Task<bool> ExistsAsync(
            int id,
            CancellationToken cancellationToken = default)
            => await _context.ApplicationUsers
                .AnyAsync(u => u.Id == id, cancellationToken);

        public async Task<bool> EmailExistsAsync(
            string email,
            CancellationToken cancellationToken = default)
            => await _context.ApplicationUsers
                .AnyAsync(u => u.Email == email, cancellationToken);

        public async Task AddAsync(
            ApplicationUser user,
            CancellationToken cancellationToken = default)
            => await _context.ApplicationUsers.AddAsync(user, cancellationToken);

        public async Task UpdateAsync(
            ApplicationUser user,
            CancellationToken cancellationToken = default)
        {
            var existing = await _context.ApplicationUsers
                .FirstOrDefaultAsync(u => u.Id == user.Id, cancellationToken)
                ?? throw new KeyNotFoundException($"User {user.Id} not found");

            _context.Entry(existing).CurrentValues.SetValues(user);
            existing.UpdatedAt = DateTime.UtcNow;
        }

        public async Task DeleteAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            var user = await _context.ApplicationUsers
                .FirstOrDefaultAsync(u => u.Id == id, cancellationToken)
                ?? throw new KeyNotFoundException($"User {id} not found");

            // soft delete
            user.IsActive = false;
            user.UpdatedAt = DateTime.UtcNow;
        }

        public async Task<ApplicationUser?> GetLastUserAsync(CancellationToken cancellationToken)
        {
            return await _context.ApplicationUsers
                .Where(u => u.UserCode != null)
                .OrderByDescending(u => u.Id)
                .FirstOrDefaultAsync(cancellationToken);
        }
    }
}