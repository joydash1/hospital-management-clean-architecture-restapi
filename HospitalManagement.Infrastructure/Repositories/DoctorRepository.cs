using HospitalManagement.Core.Entities;
using HospitalManagement.Core.Interfaces.DoctorInterfaces;
using HospitalManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace HospitalManagement.Infrastructure.Repositories
{
    public class DoctorRepository : IDoctorRepository
    {
        private readonly HospitalManagentDbContext _context;

        public DoctorRepository(HospitalManagentDbContext context)
        {
            _context = context;
        }

        // ───────────────────────── GET ALL ─────────────────────────
        public async Task<List<Doctor>> GetAllAsync(
            CancellationToken cancellationToken = default)
            => await _context.Doctors
                .Where(d => d.IsActive)
                .AsNoTracking()
                .ToListAsync(cancellationToken);

        // ───────────────────────── GET BY ID ─────────────────────────
        public async Task<Doctor?> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default)
            => await _context.Doctors
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.Id == id, cancellationToken);

        // ───────────────────────── GET BY EMAIL ─────────────────────────
        public async Task<Doctor?> GetByEmailAsync(
            string email,
            CancellationToken cancellationToken = default)
            => await _context.Doctors
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.Email == email, cancellationToken);

        // ───────────────────────── EXISTS ─────────────────────────
        public async Task<bool> ExistsAsync(
            int id,
            CancellationToken cancellationToken = default)
            => await _context.Doctors
                .AnyAsync(d => d.Id == id, cancellationToken);

        // ───────────────────────── EMAIL EXISTS ─────────────────────────
        public async Task<bool> EmailExistsAsync(
            string email,
            CancellationToken cancellationToken = default)
            => await _context.Doctors
                .AnyAsync(d => d.Email == email, cancellationToken);

        // ───────────────────────── ADD ─────────────────────────
        public async Task AddAsync(
            Doctor doctor,
            CancellationToken cancellationToken = default)
            => await _context.Doctors.AddAsync(doctor, cancellationToken);

        // ───────────────────────── UPDATE ─────────────────────────
        public async Task UpdateAsync(
            Doctor doctor,
            CancellationToken cancellationToken = default)
        {
            var existing = await _context.Doctors
                .FirstOrDefaultAsync(d => d.Id == doctor.Id, cancellationToken)
                ?? throw new KeyNotFoundException($"Doctor {doctor.Id} not found");

            _context.Entry(existing).CurrentValues.SetValues(doctor);
            existing.UpdatedAt = DateTime.UtcNow;
        }

        // ───────────────────────── DELETE (SOFT DELETE) ─────────────────────────
        public async Task DeleteAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            var doctor = await _context.Doctors
                .FirstOrDefaultAsync(d => d.Id == id, cancellationToken)
                ?? throw new KeyNotFoundException($"Doctor {id} not found");

            doctor.IsActive = false;
            doctor.UpdatedAt = DateTime.UtcNow;
        }

        // ───────────────────────── GET LAST DOCTOR ─────────────────────────
        public async Task<Doctor?> GetLastDoctorAsync(
            CancellationToken cancellationToken = default)
        {
            return await _context.Doctors
                .Where(d => d.DoctorCode != null)
                .OrderByDescending(d => d.Id)
                .FirstOrDefaultAsync(cancellationToken);
        }
    }
}
