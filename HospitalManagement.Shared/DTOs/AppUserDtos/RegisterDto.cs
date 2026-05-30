using HospitalManagement.Shared.Enmus;
using System;
using System.Collections.Generic;
using System.Text;

namespace HospitalManagement.Shared.DTOs.AppUserDtos
{
    //public record RegisterDto(
    //    string FullName,
    //    string Email,
    //    GenderType Gender,
    //    UserRoleType Role,
    //    DateOnly DateOfBirth, 
    //    string PhoneNumber,
    //    string Password,
    //    string ConfirmPassword
    //);

    public record RegisterDto
    {
        public string FullName { get; init; }
        public string Email { get; init; }
        public GenderType Gender { get; init; }
        public UserRoleType Role { get; init; }
        public DateOnly DateOfBirth { get; init; }
        public string PhoneNumber { get; init; }
        public string Password { get; init; }
        public string ConfirmPassword { get; init; }
    }
}