using HospitalManagement.Shared.Enmus;
using System;
using System.Collections.Generic;
using System.Text;

namespace HospitalManagement.Shared.DTOs.AppUserDtos
{
    public record AuthResponseDto(
        int Id,
        string UserCode,
        string FullName,
        string Email,
        string PhoneNumber,
        GenderType Gender,
        DateOnly DateOfBirth,
        UserRoleType Role,
        string? ProfileImageUrl,
        string Token,
        string RefreshToken,
        DateTime TokenExpiry
    );
}
