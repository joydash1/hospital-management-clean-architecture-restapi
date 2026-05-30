using System;
using System.Collections.Generic;
using System.Text;

namespace HospitalManagement.Core.DTOs.AppUserDtos
{
    public record ChangePasswordDto(
        string CurrentPassword,
        string NewPassword,
        string ConfirmNewPassword
    );
}
