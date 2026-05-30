using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace HospitalManagement.Core.DTOs.AppUserDtos
{
    public record UpdateProfileDto(
         string FullName,
         string PhoneNumber,
         IFormFile? ProfileImage
     );
}
