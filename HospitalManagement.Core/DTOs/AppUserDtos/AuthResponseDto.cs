using HospitalManagement.Core.Enmus;
using System;
using System.Collections.Generic;
using System.Text;

namespace HospitalManagement.Core.DTOs.AppUserDtos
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
