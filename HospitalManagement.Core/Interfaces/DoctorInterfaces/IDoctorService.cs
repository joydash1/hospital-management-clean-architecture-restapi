using HospitalManagement.Core.DTOs;
using HospitalManagement.Core.DTOs.DoctorDtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace HospitalManagement.Core.Interfaces.DoctorInterfaces
{
    public interface IDoctorService
    {
        Task<Result<List<DoctorListDto>>> GetAllAsync(CancellationToken cancellationToken);
        Task<Result<DoctorDetailsDto>> GetByIdAsync(int id, CancellationToken cancellationToken);
        Task<Result<DoctorDetailsDto>> CreateAsync(CreateDoctorDto dto, CancellationToken cancellationToken);
        Task<Result<bool>> UpdateAsync(int id, UpdateDoctorDto dto, CancellationToken cancellationToken);
        Task<Result<bool>> DeleteAsync(int id, CancellationToken cancellationToken);
        Task<Result<bool>> ToggleStatusAsync(int id, CancellationToken cancellationToken);
    }
}
