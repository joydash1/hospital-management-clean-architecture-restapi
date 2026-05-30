using System;
using System.Collections.Generic;
using System.Text;

namespace HospitalManagement.Core.Entities
{
    public class RefreshToken
    {
        public int Id { get; set; }

        // ── FK to ApplicationUser ──
        public int UserId { get; set; }
        public ApplicationUser User { get; set; } = null!;

        // ── Token ──
        public string Token { get; set; } = string.Empty;
        public DateTime ExpiresAt { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // ── Revocation ──
        public bool IsRevoked { get; set; } = false;
        public DateTime? RevokedAt { get; set; }

        // ── Device / IP (optional but recommended) ──
        public string? CreatedByIp { get; set; }
        public string? RevokedByIp { get; set; }

        // ── Computed ──
        public bool IsExpired => DateTime.UtcNow >= ExpiresAt;
        public bool IsActive => !IsRevoked && !IsExpired;
    }
}
