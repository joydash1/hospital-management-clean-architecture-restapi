using System;
using System.Collections.Generic;
using System.Text;

namespace HospitalManagement.Shared.DTOs.AppUserDtos
{
    public record ChangePasswordDto(
        string CurrentPassword,
        string NewPassword,
        string ConfirmNewPassword
    );
}
