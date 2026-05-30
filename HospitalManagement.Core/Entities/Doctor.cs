using HospitalManagement.Core.Enmus;
using System;
using System.Collections.Generic;
using System.Text;

namespace HospitalManagement.Core.Entities
{ 
    public class Doctor
    {
      
        public int Id { get; set; }

        public string DoctorCode { get; set; } = string.Empty;

        public string FullName { get; set; } = string.Empty;

        
        public string? Specialization { get; set; }

        
        public string? Designation { get; set; }

       
        public GenderType? Gender { get; set; }

        public DateTime? DateOfBirth { get; set; }

        
        public string? BloodGroup { get; set; }

        
        public string PhoneNumber { get; set; } = string.Empty;

        
        public string? Email { get; set; }

        
        public string? Address { get; set; }

        
        public string? Qualification { get; set; }

        
        public string? Department { get; set; }

        
        public decimal ConsultationFee { get; set; }

        
        public decimal Salary { get; set; }

        public int ExperienceInYears { get; set; }

        public DateTime JoiningDate { get; set; } = DateTime.UtcNow;

        
        public string? ProfileImageUrl { get; set; }

       
        public string? LicenseNumber { get; set; }

       
        public string? NationalId { get; set; }

        public bool IsAvailable { get; set; } = true;

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

       
        public int? CreatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }

        
        public int? UpdatedBy { get; set; }
    }
}
