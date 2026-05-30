using HospitalManagement.Core.Interfaces.GlobalInterfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace HospitalManagement.Core.Services.GlobalServices
{
    public class FileService : IFileService
    {
        private readonly IWebHostEnvironment _env;
        private readonly string[] _allowedExtensions = [".jpg", ".jpeg", ".png", ".webp"];
        private const long MaxFileSize = 2 * 1024 * 1024; // 2MB

        public FileService(IWebHostEnvironment env)
        {
            _env = env;
        }

        public async Task<string> SaveProfileImageAsync(IFormFile file)
        {
            // validate extension
            var extension = Path.GetExtension(file.FileName).ToLower();
            if (!_allowedExtensions.Contains(extension))
                throw new InvalidOperationException("Only jpg, jpeg, png, webp allowed");

            // validate size
            if (file.Length > MaxFileSize)
                throw new InvalidOperationException("Image size must be max 2MB");

            // create folder
            var folderPath = Path.Combine(_env.WebRootPath, "uploads", "users");
            Directory.CreateDirectory(folderPath);

            // unique filename
            var fileName = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(folderPath, fileName);

            // save
            await using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream);

            return $"/uploads/users/{fileName}";
        }

        public void DeleteProfileImage(string? imagePath)
        {
            if (string.IsNullOrEmpty(imagePath)) return;

            var fullPath = Path.Combine(
                _env.WebRootPath,
                imagePath.TrimStart('/'));

            if (File.Exists(fullPath))
                File.Delete(fullPath);
        }
    }
}
