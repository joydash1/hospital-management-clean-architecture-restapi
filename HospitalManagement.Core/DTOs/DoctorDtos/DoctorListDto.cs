using System;
using System.Collections.Generic;
using System.Text;

namespace HospitalManagement.Core.DTOs.DoctorDtos
{
    public record DoctorListDto(
        int Id,
        string DoctorCode,
        string FullName,
        string Department,
        string Specialization,
        string PhoneNumber,
        string Email,
        decimal ConsultationFee,
        bool IsAvailable,
        bool IsActive
    );
}
