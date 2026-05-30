using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace HospitalManagement.Shared.DTOs.AppUserDtos
{
    public record UpdateProfileDto(
         string FullName,
         string PhoneNumber,
         IFormFile? ProfileImage
     );
}
