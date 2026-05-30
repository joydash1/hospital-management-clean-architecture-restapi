using HospitalManagement.Core.DTOs;
using HospitalManagement.Core.DTOs.AppUserDtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace HospitalManagement.Core.Interfaces.AppUserInterfaces
{
    public interface IApplicationUserService
    {
        Task<Result<List<AuthResponseDto>>> GetAllAsync(CancellationToken cancellationToken = default);

        Task<Result<AuthResponseDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default);

        Task<Result<AuthResponseDto>> RegisterAsync(RegisterDto dto, CancellationToken cancellationToken = default);

        Task<Result<AuthResponseDto>> LoginAsync(LoginDto dto, CancellationToken cancellationToken = default);

        Task<Result<bool>> UpdateAsync(int id, UpdateProfileDto dto, CancellationToken cancellationToken = default);

        Task<Result<bool>> DeleteAsync(int id, CancellationToken cancellationToken = default);

        Task<Result<bool>> ChangePasswordAsync(int id, ChangePasswordDto dto, CancellationToken cancellationToken = default);

        // ── JWT ──
        Task<Result<AuthResponseDto>> RefreshTokenAsync(RefreshTokenDto dto, CancellationToken cancellationToken = default);

        Task<Result<bool>> RevokeTokenAsync(string refreshToken, CancellationToken cancellationToken = default);
    }
}
