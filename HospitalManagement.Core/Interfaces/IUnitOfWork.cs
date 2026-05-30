using HospitalManagement.Core.Interfaces.AppUserInterfaces;
using HospitalManagement.Core.Interfaces.DoctorInterfaces;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Text;

namespace HospitalManagement.Core.Interfaces
{
    public interface IUnitOfWork : IAsyncDisposable
    {
        IApplicationUserRepository Users { get; }
        IRefreshTokenRepository RefreshTokens { get; }
        IDoctorRepository Doctors { get; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
        Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default);
        Task CommitAsync(CancellationToken cancellationToken = default);
        Task RollbackAsync(CancellationToken cancellationToken = default);
    }
}
