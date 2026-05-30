using HospitalManagement.Core.Enmus;
using System;
using System.Collections.Generic;
using System.Text;

namespace HospitalManagement.Core.DTOs.DoctorDtos
{
    public record DoctorDetailsDto(
        int Id,
        string DoctorCode,
        string FullName,
        string Specialization,
        string Designation,
        GenderType? Gender,
        DateTime? DateOfBirth,
        string BloodGroup,
        string PhoneNumber,
        string Email,
        string Address,
        string Qualification,
        string Department,
        decimal ConsultationFee,
        decimal Salary,
        int ExperienceInYears,
        DateTime JoiningDate,
        string ProfileImageUrl,
        string LicenseNumber,
        string NationalId,
        bool IsAvailable,
        bool IsActive
    );
}
