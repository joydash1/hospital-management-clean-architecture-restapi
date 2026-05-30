using HospitalManagement.Core.Interfaces.GlobalInterfaces;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;

namespace HospitalManagement.Core.Services.GlobalServices
{
    public class CurrentUserService : ICurrentUserService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CurrentUserService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public int UserId =>
            int.Parse(_httpContextAccessor.HttpContext?
                .User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");

        public string Email =>
            _httpContextAccessor.HttpContext?
                .User.FindFirstValue(ClaimTypes.Email) ?? "";

        public string Role =>
            _httpContextAccessor.HttpContext?
                .User.FindFirstValue(ClaimTypes.Role) ?? "";
    }
}
