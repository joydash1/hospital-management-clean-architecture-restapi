using HospitalManagement.Core.DTOs.DoctorDtos;
using HospitalManagement.Core.Interfaces.DoctorInterfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagement.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DoctorController : ControllerBase
    {
        private readonly IDoctorService _doctorService;

        public DoctorController(IDoctorService doctorService)
        {
            _doctorService = doctorService;
        }

        // ─────────────────────────────
        // GET: api/doctor
        // ─────────────────────────────
        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var result = await _doctorService.GetAllAsync(cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        // ─────────────────────────────
        // GET: api/doctor/{id}
        // ─────────────────────────────
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var result = await _doctorService.GetByIdAsync(id, cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        // ─────────────────────────────
        // POST: api/doctor
        // ─────────────────────────────
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateDoctorDto dto, CancellationToken cancellationToken)
        {
            var result = await _doctorService.CreateAsync(dto, cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        // ─────────────────────────────
        // PUT: api/doctor/{id}
        // ─────────────────────────────
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateDoctorDto dto, CancellationToken cancellationToken)
        {
            var result = await _doctorService.UpdateAsync(id, dto, cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        // ─────────────────────────────
        // DELETE: api/doctor/{id}
        // ─────────────────────────────
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var result = await _doctorService.DeleteAsync(id, cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        // ─────────────────────────────
        // PATCH: api/doctor/toggle-status/{id}
        // ─────────────────────────────
        [HttpPatch("toggle-status/{id:int}")]
        public async Task<IActionResult> ToggleStatus(int id, CancellationToken cancellationToken)
        {
            var result = await _doctorService.ToggleStatusAsync(id, cancellationToken);
            return StatusCode(result.StatusCode, result);
        }
    }
}
