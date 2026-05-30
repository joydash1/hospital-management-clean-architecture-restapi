using HospitalManagement.Core.Entities;
using HospitalManagement.Core.Interfaces.AppUserInterfaces;
using HospitalManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace HospitalManagement.Infrastructure.Repositories
{
    public class RefreshTokenRepository : IRefreshTokenRepository
    {
        private readonly HospitalManagentDbContext _context;

        public RefreshTokenRepository(HospitalManagentDbContext context)
            => _context = context;

        public async Task<RefreshToken?> GetByTokenAsync(string token, CancellationToken cancellation)
            => await _context.RefreshTokens
                .FirstOrDefaultAsync(r => r.Token == token, cancellation);

        public async Task AddAsync(RefreshToken token, CancellationToken cancellation)
            => await _context.RefreshTokens.AddAsync(token, cancellation);

        public async Task UpdateAsync(RefreshToken token, CancellationToken cancellation)
            => _context.RefreshTokens.Update(token);
    }
}
