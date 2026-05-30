using System;
using System.Collections.Generic;
using System.Text;

namespace HospitalManagement.Shared.DTOs.AppUserDtos
{
    public record LoginDto(
         string Email,
         string Password
     );
}
