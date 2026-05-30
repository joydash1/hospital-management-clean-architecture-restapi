using HospitalManagement.Shared.DTOs;
using HospitalManagement.Shared.DTOs.AppUserDtos;

namespace HospitalManagement.Client.Interfaces
{
    public interface IAuthService
    {
        Task<Result<AuthResponseDto>> RegisterAsync(RegisterDto dto);
        Task<Result<AuthResponseDto>> LoginAsync(LoginDto dto);
    }
}
