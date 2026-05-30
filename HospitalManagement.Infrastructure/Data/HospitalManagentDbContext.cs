using HospitalManagement.Core.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace HospitalManagement.Infrastructure.Data
{
    public class HospitalManagentDbContext : DbContext
    {
        public HospitalManagentDbContext(DbContextOptions<HospitalManagentDbContext> options)
            : base(options)
        {
        }
        public DbSet<ApplicationUser> ApplicationUsers { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }
        public DbSet<Doctor> Doctors { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Doctor>()
                .Property(e => e.Salary)
                .HasPrecision(18, 4);
            modelBuilder.Entity<Doctor>()
                .Property(e => e.ConsultationFee)
                .HasPrecision(18, 4);
        }
    }
}

