using HospitalManagement.Core.DTOs.AppUserDtos;
using HospitalManagement.Core.Interfaces.AppUserInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HospitalManagement.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IApplicationUserService _userService;

        public AuthController(IApplicationUserService userService)
        {
            _userService = userService;
        }

        // ─────────────────────────────────────────
        // POST api/auth/register
        // ─────────────────────────────────────────
        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register(
            [FromBody] RegisterDto dto,
            CancellationToken ct)
        {
            var result = await _userService.RegisterAsync(dto, ct);
            return StatusCode(result.StatusCode, result);
        }

        // ─────────────────────────────────────────
        // POST api/auth/login
        // ─────────────────────────────────────────
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login(
            [FromBody] LoginDto dto,
            CancellationToken ct)
        {
            var result = await _userService.LoginAsync(dto, ct);
            return StatusCode(result.StatusCode, result);
        }

        // ─────────────────────────────────────────
        // POST api/auth/refresh
        // ─────────────────────────────────────────
        [HttpPost("refresh")]
        [AllowAnonymous]
        public async Task<IActionResult> Refresh(
            [FromBody] RefreshTokenDto dto,
            CancellationToken ct)
        {
            var result = await _userService.RefreshTokenAsync(dto, ct);
            return StatusCode(result.StatusCode, result);
        }

        // ─────────────────────────────────────────
        // POST api/auth/revoke  (logout)
        // ─────────────────────────────────────────
        [HttpPost("revoke")]
        [Authorize]
        public async Task<IActionResult> Revoke(
            [FromBody] RevokeTokenDto dto,
            CancellationToken ct)
        {
            var result = await _userService.RevokeTokenAsync(dto.RefreshToken, ct);
            return StatusCode(result.StatusCode, result);
        }

        // ─────────────────────────────────────────
        // GET api/auth/me
        // ─────────────────────────────────────────
        [HttpGet("me")]
        [Authorize]
        public async Task<IActionResult> Me(CancellationToken ct)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var result = await _userService.GetByIdAsync(userId, ct);
            return StatusCode(result.StatusCode, result);
        }

        // ─────────────────────────────────────────
        // PUT api/auth/update-profile
        // ─────────────────────────────────────────
        [HttpPut("update-profile")]
        [Authorize]
        public async Task<IActionResult> UpdateProfile(
            [FromForm] UpdateProfileDto dto,
            CancellationToken ct)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var result = await _userService.UpdateAsync(userId, dto, ct);
            return StatusCode(result.StatusCode, result);
        }

        // ─────────────────────────────────────────
        // PUT api/auth/change-password
        // ─────────────────────────────────────────
        [HttpPut("change-password")]
        [Authorize]
        public async Task<IActionResult> ChangePassword(
            [FromBody] ChangePasswordDto dto,
            CancellationToken ct)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var result = await _userService.ChangePasswordAsync(userId, dto, ct);
            return StatusCode(result.StatusCode, result);
        }

        // ─────────────────────────────────────────
        // DELETE api/auth/{id}  (Admin only)
        // ─────────────────────────────────────────
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var result = await _userService.DeleteAsync(id, ct);
            return StatusCode(result.StatusCode, result);
        }

        // ─────────────────────────────────────────
        // GET api/auth/users  (Admin only)
        // ─────────────────────────────────────────
        [HttpGet("users")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAll(CancellationToken ct)
        {
            var result = await _userService.GetAllAsync(ct);
            return StatusCode(result.StatusCode, result);
        }
    }
}
