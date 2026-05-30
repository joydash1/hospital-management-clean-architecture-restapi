using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace HospitalManagement.Core.Interfaces.GlobalInterfaces
{
    public interface IFileService
    {
        Task<string> SaveProfileImageAsync(IFormFile file);
        void DeleteProfileImage(string? imagePath);
    }
}
