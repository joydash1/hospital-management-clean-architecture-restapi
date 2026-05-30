using FluentValidation;
using HospitalManagement.Core.DTOs;
using HospitalManagement.Core.DTOs.AppUserDtos;
using HospitalManagement.Core.Enmus;
using HospitalManagement.Core.Entities;
using HospitalManagement.Core.Interfaces;
using HospitalManagement.Core.Interfaces.AppUserInterfaces;
using HospitalManagement.Core.Interfaces.GlobalInterfaces;
using Microsoft.Extensions.Configuration;

namespace HospitalManagement.Core.Services.AppUserServices
{
    public class ApplicationUserService : IApplicationUserService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPasswordService _passwordService;
        private readonly IFileService _fileService;
        private readonly IJwtService _jwtService;
        private readonly IConfiguration _configuration;
        private readonly IValidator<RegisterDto> _registerValidator;
        private readonly IValidator<LoginDto> _loginValidator;
        private readonly IValidator<UpdateProfileDto> _updateValidator;
        private readonly IValidator<ChangePasswordDto> _changePasswordValidator;

        public ApplicationUserService(
            IUnitOfWork unitOfWork,
            IPasswordService passwordService,
            IFileService fileService,
            IJwtService jwtService,
            IConfiguration configuration,
            IValidator<RegisterDto> registerValidator,
            IValidator<LoginDto> loginValidator,
            IValidator<UpdateProfileDto> updateValidator,
            IValidator<ChangePasswordDto> changePasswordValidator)
        {
            _unitOfWork = unitOfWork;
            _passwordService = passwordService;
            _fileService = fileService;
            _jwtService = jwtService;
            _configuration = configuration;
            _registerValidator = registerValidator;
            _loginValidator = loginValidator;
            _updateValidator = updateValidator;
            _changePasswordValidator = changePasswordValidator;
        }

        // ── GET ALL ──
        public async Task<Result<List<AuthResponseDto>>> GetAllAsync(
            CancellationToken cancellationToken = default)
        {
            var users = await _unitOfWork.Users.GetAllAsync(cancellationToken);

            return new Result<List<AuthResponseDto>>
            {
                IsSuccess = true,
                Data = users.Select(MapToResponse).ToList(),
                Message = "Users retrieved successfully",
                StatusCode = 200
            };
        }

        // ── GET BY ID ──
        public async Task<Result<AuthResponseDto>> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(id, cancellationToken)
                ?? throw new KeyNotFoundException($"User {id} not found");

            return new Result<AuthResponseDto>
            {
                IsSuccess = true,
                Data = MapToResponse(user),
                Message = "User retrieved successfully",
                StatusCode = 200
            };
        }

        // ── REGISTER ──
        public async Task<Result<AuthResponseDto>> RegisterAsync(
            RegisterDto dto,
            CancellationToken cancellationToken = default)
        {
            var validationResult = await _registerValidator.ValidateAsync(dto, cancellationToken);

            if (!validationResult.IsValid)
                return new Result<AuthResponseDto>
                {
                    IsSuccess = false,
                    Data = null,
                    Message = string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage)),
                    StatusCode = 400
                };

            if (await _unitOfWork.Users.EmailExistsAsync(dto.Email, cancellationToken))
                return new Result<AuthResponseDto>
                {
                    IsSuccess = false,
                    Data = null,
                    Message = "Email already registered",
                    StatusCode = 409
                };

            var (hash, salt) = _passwordService.HashPassword(dto.Password);

            var user = new ApplicationUser
            {
                UserCode = await GenerateUserCodeAsync(dto.FullName, cancellationToken),
                FullName = dto.FullName,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber,
                Gender = dto.Gender,
                DateOfBirth = dto.DateOfBirth,
                PasswordHash = hash,
                PasswordSalt = salt,
                Role = UserRoleType.User,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            await _unitOfWork.Users.AddAsync(user, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return new Result<AuthResponseDto>
            {
                IsSuccess = true,
                Data = MapToResponse(user),
                Message = "Registration successful",
                StatusCode = 201
            };
        }

        // ── LOGIN ──
        public async Task<Result<AuthResponseDto>> LoginAsync(
            LoginDto dto,
            CancellationToken cancellationToken = default)
        {
            var validationResult = await _loginValidator.ValidateAsync(dto, cancellationToken);

            if (!validationResult.IsValid)
                return new Result<AuthResponseDto>
                {
                    IsSuccess = false,
                    Data = null,
                    Message = string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage)),
                    StatusCode = 400
                };

            var user = await _unitOfWork.Users.GetByEmailAsync(dto.Email, cancellationToken)
                ?? throw new UnauthorizedAccessException("Invalid email or password");

            if (!_passwordService.VerifyPassword(dto.Password, user.PasswordHash, user.PasswordSalt))
                throw new UnauthorizedAccessException("Invalid email or password");

            if (!user.IsActive)
                throw new UnauthorizedAccessException("Account is deactivated");

            // ── Generate tokens ──
            var accessToken = _jwtService.GenerateAccessToken(user);
            var refreshToken = await CreateRefreshTokenAsync(user.Id, cancellationToken);

            user.LastLoginAt = DateTime.UtcNow;
            await _unitOfWork.Users.UpdateAsync(user, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return new Result<AuthResponseDto>
            {
                IsSuccess = true,
                Data = new AuthResponseDto(
                    user.Id,
                    user.UserCode,
                    user.FullName,
                    user.Email,
                    user.PhoneNumber,
                    user.Gender,
                    user.DateOfBirth,
                    user.Role,
                    user.ProfileImageUrl,
                    accessToken,
                    refreshToken.Token,
                    DateTime.UtcNow.AddMinutes(_jwtService.AccessTokenExpiryMinutes)
                ),
                Message = "Login successful",
                StatusCode = 200
            };
        }

        // ── REFRESH TOKEN ──
        public async Task<Result<AuthResponseDto>> RefreshTokenAsync(
            RefreshTokenDto dto,
            CancellationToken cancellationToken = default)
        {
            // 1 — Validate the expired access token and extract claims
            var principal = _jwtService.GetPrincipalFromExpiredToken(dto.AccessToken);

            if (principal is null)
                return new Result<AuthResponseDto>
                {
                    IsSuccess = false,
                    Data = null,
                    Message = "Invalid access token",
                    StatusCode = 401
                };

            // 2 — Get userId from claims
            var userIdClaim = principal.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdClaim, out int userId))
                return new Result<AuthResponseDto>
                {
                    IsSuccess = false,
                    Data = null,
                    Message = "Invalid token claims",
                    StatusCode = 401
                };

            // 3 — Load user
            var user = await _unitOfWork.Users.GetByIdAsync(userId, cancellationToken)
                ?? throw new KeyNotFoundException($"User {userId} not found");

            if (!user.IsActive)
                return new Result<AuthResponseDto>
                {
                    IsSuccess = false,
                    Data = null,
                    Message = "Account is deactivated",
                    StatusCode = 401
                };

            // 4 — Validate the refresh token from DB
            var storedToken = await _unitOfWork.RefreshTokens
                .GetByTokenAsync(dto.RefreshToken, cancellationToken);

            if (storedToken is null || !storedToken.IsActive || storedToken.UserId != userId)
                return new Result<AuthResponseDto>
                {
                    IsSuccess = false,
                    Data = null,
                    Message = "Invalid or expired refresh token",
                    StatusCode = 401
                };

            // 5 — Rotate: revoke old, issue new
            storedToken.IsRevoked = true;
            storedToken.RevokedAt = DateTime.UtcNow;
            await _unitOfWork.RefreshTokens.UpdateAsync(storedToken, cancellationToken);

            var newAccessToken = _jwtService.GenerateAccessToken(user);
            var newRefreshToken = await CreateRefreshTokenAsync(user.Id, cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return new Result<AuthResponseDto>
            {
                IsSuccess = true,
                Data = new AuthResponseDto(
                    user.Id,
                    user.UserCode,
                    user.FullName,
                    user.Email,
                    user.PhoneNumber,
                    user.Gender,
                    user.DateOfBirth,
                    user.Role,
                    user.ProfileImageUrl,
                    newAccessToken,
                    newRefreshToken.Token,
                    DateTime.UtcNow.AddMinutes(_jwtService.AccessTokenExpiryMinutes)
                ),
                Message = "Token refreshed successfully",
                StatusCode = 200
            };
        }

        // ── REVOKE TOKEN (Logout) ──
        public async Task<Result<bool>> RevokeTokenAsync(
            string refreshToken,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(refreshToken))
                return new Result<bool>
                {
                    IsSuccess = false,
                    Data = false,
                    Message = "Refresh token is required",
                    StatusCode = 400
                };

            var storedToken = await _unitOfWork.RefreshTokens
                .GetByTokenAsync(refreshToken, cancellationToken);

            if (storedToken is null || !storedToken.IsActive)
                return new Result<bool>
                {
                    IsSuccess = false,
                    Data = false,
                    Message = "Invalid or already revoked token",
                    StatusCode = 400
                };

            storedToken.IsRevoked = true;
            storedToken.RevokedAt = DateTime.UtcNow;

            await _unitOfWork.RefreshTokens.UpdateAsync(storedToken, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return new Result<bool>
            {
                IsSuccess = true,
                Data = true,
                Message = "Logged out successfully",
                StatusCode = 200
            };
        }

        // ── UPDATE ──
        public async Task<Result<bool>> UpdateAsync(
            int id,
            UpdateProfileDto dto,
            CancellationToken cancellationToken = default)
        {
            var validationResult = await _updateValidator.ValidateAsync(dto, cancellationToken);

            if (!validationResult.IsValid)
                return new Result<bool>
                {
                    IsSuccess = false,
                    Data = false,
                    Message = string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage)),
                    StatusCode = 400
                };

            var user = await _unitOfWork.Users.GetByIdAsync(id, cancellationToken)
                ?? throw new KeyNotFoundException($"User {id} not found");

            if (dto.ProfileImage is not null)
            {
                _fileService.DeleteProfileImage(user.ProfileImagePath);
                user.ProfileImagePath = await _fileService.SaveProfileImageAsync(dto.ProfileImage);
            }

            user.FullName = dto.FullName;
            user.PhoneNumber = dto.PhoneNumber;
            user.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.Users.UpdateAsync(user, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return new Result<bool>
            {
                IsSuccess = true,
                Data = true,
                Message = "User updated successfully",
                StatusCode = 200
            };
        }

        // ── DELETE ──
        public async Task<Result<bool>> DeleteAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            if (!await _unitOfWork.Users.ExistsAsync(id, cancellationToken))
                throw new KeyNotFoundException($"User {id} not found");

            await _unitOfWork.Users.DeleteAsync(id, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return new Result<bool>
            {
                IsSuccess = true,
                Data = true,
                Message = "User deleted successfully",
                StatusCode = 200
            };
        }

        // ── CHANGE PASSWORD ──
        public async Task<Result<bool>> ChangePasswordAsync(
            int id,
            ChangePasswordDto dto,
            CancellationToken cancellationToken = default)
        {
            var validationResult = await _changePasswordValidator.ValidateAsync(dto, cancellationToken);

            if (!validationResult.IsValid)
                return new Result<bool>
                {
                    IsSuccess = false,
                    Data = false,
                    Message = string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage)),
                    StatusCode = 400
                };

            var user = await _unitOfWork.Users.GetByIdAsync(id, cancellationToken)
                ?? throw new KeyNotFoundException($"User {id} not found");

            if (!_passwordService.VerifyPassword(dto.CurrentPassword, user.PasswordHash, user.PasswordSalt))
                throw new UnauthorizedAccessException("Current password is incorrect");

            var (hash, salt) = _passwordService.HashPassword(dto.NewPassword);

            user.PasswordHash = hash;
            user.PasswordSalt = salt;
            user.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.Users.UpdateAsync(user, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return new Result<bool>
            {
                IsSuccess = true,
                Data = true,
                Message = "Password changed successfully",
                StatusCode = 200
            };
        }

        // ── PRIVATE HELPERS ──

        private async Task<RefreshToken> CreateRefreshTokenAsync(
            int userId,
            CancellationToken cancellationToken)
        {
            var expiryDays = int.Parse(_configuration["Jwt:RefreshTokenExpiryDays"] ?? "7");

            var token = new RefreshToken
            {
                UserId = userId,
                Token = _jwtService.GenerateRefreshToken(),
                ExpiresAt = DateTime.UtcNow.AddDays(expiryDays),
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.RefreshTokens.AddAsync(token, cancellationToken);
            return token;
        }

        private static AuthResponseDto MapToResponse(ApplicationUser user) => new(
            user.Id,
            user.UserCode,
            user.FullName,
            user.Email,
            user.PhoneNumber,
            user.Gender,
            user.DateOfBirth,
            user.Role,
            user.ProfileImageUrl,
            "",
            "",
            DateTime.MinValue
        );

        private async Task<string> GenerateUserCodeAsync(
            string fullName,
            CancellationToken cancellationToken)
        {
            var prefix = fullName[..3].ToUpper();
            var lastUser = await _unitOfWork.Users.GetLastUserAsync(cancellationToken);

            if (lastUser?.UserCode is null)
                return $"{prefix}-001";

            var parts = lastUser.UserCode.Split('-');
            if (parts.Length == 2 && int.TryParse(parts[1], out int lastNumber))
                return $"{prefix}-{(lastNumber + 1):D3}";

            return $"{prefix}-001";
        }
    }
}