using System;
using System.Collections.Generic;
using System.Text;

namespace HospitalManagement.Core.DTOs.AppUserDtos
{
    public record RefreshTokenDto(string AccessToken, string RefreshToken);

}
