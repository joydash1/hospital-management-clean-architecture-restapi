
using HospitalManagement.Core.Enmus;
using System;
using System.Collections.Generic;
using System.Text;

namespace HospitalManagement.Core.Entities
{
    public class ApplicationUser
    {
        // ── Primary Key ──
        public int Id { get; set; }

        // ── Basic Info ──
        public string UserCode { get; set; } = string.Empty;  // auto generated
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public GenderType Gender { get; set; }
        public DateOnly DateOfBirth { get; set; }               // ✅ DateOnly

        // ── Auth ──
        public string PasswordHash { get; set; } = string.Empty;
        public string PasswordSalt { get; set; } = string.Empty;

        // ── Profile Image ──
        public string? ProfileImagePath { get; set; }
        public string? ProfileImageUrl { get; set; }

        // ── Role ──
        public UserRoleType Role { get; set; } = UserRoleType.User;

        // ── Status ──
        public bool IsActive { get; set; } = true;
        public bool IsEmailVerified { get; set; } = false;
        public string? EmailVerificationToken { get; set; }

        // ── Password Reset ──
        public string? PasswordResetToken { get; set; }
        public DateTime? PasswordResetTokenExpiry { get; set; }

        // ── Audit ──
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public DateTime? LastLoginAt { get; set; }


        // Inside ApplicationUser.cs — add at the bottom of the class

        // ── Refresh Tokens ──
        public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
    }
}
