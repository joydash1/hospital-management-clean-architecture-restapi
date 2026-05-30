using HospitalManagement.Core.Enmus;
using System;
using System.Collections.Generic;
using System.Text;

namespace HospitalManagement.Core.DTOs.AppUserDtos
{
    public record RegisterDto(
        string FullName,
        string Email,
        GenderType Gender,
        UserRoleType Role,
        DateOnly DateOfBirth,
        string PhoneNumber,
        string Password,
        string ConfirmPassword
    );


}