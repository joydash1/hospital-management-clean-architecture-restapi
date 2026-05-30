using FluentValidation;
using HospitalManagement.Core.DTOs;
using HospitalManagement.Core.DTOs.DoctorDtos;
using HospitalManagement.Core.Entities;
using HospitalManagement.Core.Interfaces;
using HospitalManagement.Core.Interfaces.DoctorInterfaces;
using HospitalManagement.Core.Interfaces.GlobalInterfaces;

namespace HospitalManagement.Core.Services.DoctorServices
{
    public class DoctorService : IDoctorService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IValidator<CreateDoctorDto> _createValidator;
        private readonly IValidator<UpdateDoctorDto> _updateValidator;
        private readonly ICurrentUserService _currentUserService;

        public DoctorService(
            IUnitOfWork unitOfWork,
            IValidator<CreateDoctorDto> createValidator,
            IValidator<UpdateDoctorDto> updateValidator,
            ICurrentUserService currentUserService)
        {
            _unitOfWork = unitOfWork;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
            _currentUserService = currentUserService;
        }

        // ───────────────────────── GET ALL ─────────────────────────
        public async Task<Result<List<DoctorListDto>>> GetAllAsync(CancellationToken cancellationToken)
        {
            var doctors = await _unitOfWork.Doctors.GetAllAsync(cancellationToken);

            return new Result<List<DoctorListDto>>
            {
                IsSuccess = true,
                Data = doctors.Select(MapToListDto).ToList(),
                Message = "Doctors retrieved successfully",
                StatusCode = 200
            };
        }

        // ───────────────────────── GET BY ID ─────────────────────────
        public async Task<Result<DoctorDetailsDto>> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            var doctor = await _unitOfWork.Doctors.GetByIdAsync(id, cancellationToken);

            if (doctor == null)
            {
                return new Result<DoctorDetailsDto>
                {
                    IsSuccess = false,
                    Data = null,
                    Message = $"Doctor with ID {id} not found",
                    StatusCode = 404
                };
            }

            return new Result<DoctorDetailsDto>
            {
                IsSuccess = true,
                Data = MapToDetailsDto(doctor),
                Message = "Doctor retrieved successfully",
                StatusCode = 200
            };
        }

        // ───────────────────────── CREATE ─────────────────────────
        public async Task<Result<DoctorDetailsDto>> CreateAsync(CreateDoctorDto dto, CancellationToken cancellationToken)
        {
            var validation = await _createValidator.ValidateAsync(dto, cancellationToken);

            if (!validation.IsValid)
            {
                return new Result<DoctorDetailsDto>
                {
                    IsSuccess = false,
                    Message = string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)),
                    StatusCode = 400
                };
            }

            var doctor = new Doctor
            {
                DoctorCode = dto.DoctorCode,
                FullName = dto.FullName,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber,
                Specialization = dto.Specialization,
                Designation = dto.Designation,
                Qualification = dto.Qualification,
                ExperienceInYears = dto.ExperienceInYears,
                LicenseNumber = dto.LicenseNumber,
                Address = dto.Address,
                DateOfBirth = dto.DateOfBirth,
                Gender = dto.Gender,
                Department = dto.Department,
                ConsultationFee = dto.ConsultationFee,
                Salary = dto.Salary,
                NationalId = dto.NationalId,
                BloodGroup = dto.BloodGroup,
                IsAvailable = true,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = _currentUserService.UserId
            };

            await _unitOfWork.Doctors.AddAsync(doctor, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return new Result<DoctorDetailsDto>
            {
                IsSuccess = true,
                Data = MapToDetailsDto(doctor),
                Message = "Doctor created successfully",
                StatusCode = 201
            };
        }

        // ───────────────────────── UPDATE ─────────────────────────
        public async Task<Result<bool>> UpdateAsync(int id, UpdateDoctorDto dto, CancellationToken cancellationToken)
        {
            var validation = await _updateValidator.ValidateAsync(dto, cancellationToken);

            if (!validation.IsValid)
            {
                return new Result<bool>
                {
                    IsSuccess = false,
                    Data = false,
                    Message = string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)),
                    StatusCode = 400
                };
            }

            var doctor = await _unitOfWork.Doctors.GetByIdAsync(id, cancellationToken);

            if (doctor == null)
            {
                return new Result<bool>
                {
                    IsSuccess = false,
                    Data = false,
                    Message = $"Doctor with ID {id} not found",
                    StatusCode = 404
                };
            }
            doctor.DoctorCode = dto.DoctorCode;
            doctor.FullName = dto.FullName;
            doctor.PhoneNumber = dto.PhoneNumber;
            doctor.Specialization = dto.Specialization;
            doctor.Designation = dto.Designation;
            doctor.Qualification = dto.Qualification;
            doctor.ExperienceInYears = dto.ExperienceInYears;
            doctor.Address = dto.Address;
            doctor.Department = dto.Department;
            doctor.ConsultationFee = dto.ConsultationFee;
            doctor.Salary = dto.Salary;
            doctor.NationalId = dto.NationalId;
            doctor.BloodGroup = dto.BloodGroup;
            doctor.IsAvailable = dto.IsAvailable;
            doctor.UpdatedAt = DateTime.UtcNow;
            doctor.UpdatedBy = _currentUserService.UserId;

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return new Result<bool>
            {
                IsSuccess = true,
                Data = true,
                Message = "Doctor updated successfully",
                StatusCode = 200
            };
        }

        // ───────────────────────── DELETE (SOFT DELETE) ─────────────────────────
        public async Task<Result<bool>> DeleteAsync(int id, CancellationToken cancellationToken)
        {
            var doctor = await _unitOfWork.Doctors.GetByIdAsync(id, cancellationToken);

            if (doctor == null)
            {
                return new Result<bool>
                {
                    IsSuccess = false,
                    Data = false,
                    Message = $"Doctor with ID {id} not found",
                    StatusCode = 404
                };
            }

            doctor.IsActive = false;
            doctor.UpdatedAt = DateTime.UtcNow;
            doctor.UpdatedBy = _currentUserService.UserId;

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return new Result<bool>
            {
                IsSuccess = true,
                Data = true,
                Message = "Doctor deleted successfully",
                StatusCode = 200
            };
        }

        // ───────────────────────── TOGGLE STATUS ─────────────────────────
        public async Task<Result<bool>> ToggleStatusAsync(int id, CancellationToken cancellationToken)
        {
            var doctor = await _unitOfWork.Doctors.GetByIdAsync(id, cancellationToken);

            if (doctor == null)
            {
                return new Result<bool>
                {
                    IsSuccess = false,
                    Data = false,
                    Message = $"Doctor with ID {id} not found",
                    StatusCode = 404
                };
            }

            doctor.IsActive = !doctor.IsActive;
            doctor.UpdatedAt = DateTime.UtcNow;
            doctor.UpdatedBy = _currentUserService.UserId;

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return new Result<bool>
            {
                IsSuccess = true,
                Data = true,
                Message = doctor.IsActive ? "Doctor activated" : "Doctor deactivated",
                StatusCode = 200
            };
        }

        // ───────────────────────── MAPPERS ─────────────────────────
        private static DoctorListDto MapToListDto(Doctor d) => new(
            d.Id,
            d.DoctorCode ?? "",
            d.FullName ?? "",
            d.Department ?? "",
            d.Specialization ?? "",
            d.PhoneNumber ?? "",
            d.Email ?? "",
            d.ConsultationFee,
            d.IsAvailable,
            d.IsActive
        );

        private static DoctorDetailsDto MapToDetailsDto(Doctor d) => new(
            d.Id,
            d.DoctorCode ?? "",
            d.FullName ?? "",
            d.Specialization ?? "",
            d.Designation ?? "",
            d.Gender,
            d.DateOfBirth,
            d.BloodGroup ?? "",
            d.PhoneNumber ?? "",
            d.Email ?? "",
            d.Address ?? "",
            d.Qualification ?? "",
            d.Department ?? "",
            d.ConsultationFee,
            d.Salary,
            d.ExperienceInYears,
            d.JoiningDate,
            d.ProfileImageUrl ?? "",
            d.LicenseNumber ?? "",
            d.NationalId ?? "",
            d.IsAvailable,
            d.IsActive
        );
    }
}