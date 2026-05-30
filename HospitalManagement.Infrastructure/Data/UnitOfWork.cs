using HospitalManagement.Core.Interfaces;
using HospitalManagement.Core.Interfaces.AppUserInterfaces;
using HospitalManagement.Core.Interfaces.DoctorInterfaces;
using HospitalManagement.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Text;

namespace HospitalManagement.Infrastructure.Data
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly HospitalManagentDbContext _context;
        private IDbContextTransaction? _transaction;

        // ✅ Lazy init — only creates repository when first accessed

        // Application User Repository
        private IApplicationUserRepository? _users;
        public IApplicationUserRepository Users
            => _users ??= new ApplicationUserRepository(_context);
        // Refresh Token Repository
        private IRefreshTokenRepository? _refreshTokens;
        public IRefreshTokenRepository RefreshTokens
            => _refreshTokens ??= new RefreshTokenRepository(_context);

        // Doctor Repository
        private IDoctorRepository? _doctors;
        public IDoctorRepository Doctors
            => _doctors ??= new DoctorRepository(_context);


        public UnitOfWork(HospitalManagentDbContext context)
        {
            _context = context;
        }

        public async Task<int> SaveChangesAsync(
            CancellationToken cancellationToken = default)
            => await _context.SaveChangesAsync(cancellationToken);

        public async Task<IDbContextTransaction> BeginTransactionAsync(
            CancellationToken cancellationToken = default)
        {
            _transaction = await _context.Database
                .BeginTransactionAsync(cancellationToken);
            return _transaction;
        }

        public async Task CommitAsync(
            CancellationToken cancellationToken = default)
        {
            if (_transaction is not null)
            {
                await _transaction.CommitAsync(cancellationToken);
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        public async Task RollbackAsync(
            CancellationToken cancellationToken = default)
        {
            if (_transaction is not null)
            {
                await _transaction.RollbackAsync(cancellationToken);
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }


        public async ValueTask DisposeAsync()
        {
            if (_transaction is not null)
                await _transaction.DisposeAsync();

            await _context.DisposeAsync();
        }
    }
}
