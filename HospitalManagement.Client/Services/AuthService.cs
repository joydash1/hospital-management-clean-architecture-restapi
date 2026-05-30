using HospitalManagement.Client.Interfaces;
using HospitalManagement.Shared.DTOs;
using HospitalManagement.Shared.DTOs.AppUserDtos;
using System.Net.Http.Json;

namespace HospitalManagement.Client.Services
{
    public class AuthService : IAuthService
    {
        private readonly HttpClient _http;

        public AuthService(HttpClient http)
        {
            _http = http;
        }

        public async Task<Result<AuthResponseDto>> RegisterAsync(RegisterDto dto)
        {
            var response = await _http.PostAsJsonAsync("api/auth/register", dto);
            var result = await response.Content
                .ReadFromJsonAsync<Result<AuthResponseDto>>();
            return result!;
        }

        public async Task<Result<AuthResponseDto>> LoginAsync(LoginDto dto)
        {
            var response = await _http.PostAsJsonAsync("api/auth/login", dto);
            var result = await response.Content
                .ReadFromJsonAsync<Result<AuthResponseDto>>();
            return result!;
        }
    }
}
