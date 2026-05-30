using System;
using System.Collections.Generic;
using System.Text;

namespace HospitalManagement.Core.DTOs.AppUserDtos
{
    public record LoginDto(
         string Email,
         string Password
     );
}
