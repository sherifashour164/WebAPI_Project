using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAPI_Project.Data;
using WebAPI_Project.Dtos.PatientDtos;
using WebAPI_Project.Entities;

namespace WebAPI_Project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PatientsController : ControllerBase
    {
        private readonly ApplicationDbContext _dbContext;

        public PatientsController(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        // CRUD (Create, Get All, Get By ID, Update, Delete)

        [HttpGet("GetAllPatients")]
        public async Task<IActionResult> GetAllPatients()
        {
            var patients = await _dbContext.Patients
                .Select(p => new GetPatientResponse
                {
                    Id = p.Id,
                    Name = p.Name,
                    DateOfBirth = p.DateOfBirth
                })
                .ToListAsync();

            return Ok(patients);
        }

        [HttpGet("GetById")]
        public async Task<IActionResult> GetById(int id)
        {
            var patient = await _dbContext.Patients.FirstOrDefaultAsync(p => p.Id == id);

            if (patient is null)
                return NotFound($"Patient with ID = {id} is not found.");

            var response = new GetPatientResponse
            {
                Id = patient.Id,
                Name = patient.Name,
                DateOfBirth = patient.DateOfBirth
            };

            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreatePatientRequest request)
        {
            var patient = new Patient
            {
                Name = request.Name,
                DateOfBirth = request.DateOfBirth
            };

            await _dbContext.Patients.AddAsync(patient);
            await _dbContext.SaveChangesAsync();

            return Created();
        }

        [HttpPut]
        public async Task<IActionResult> Update(UpdatePatientRequest request)
        {
            var patient = await _dbContext.Patients.FirstOrDefaultAsync(p => p.Id == request.Id);

            if (patient is null)
                return NotFound();

            patient.Name = request.Name;
            patient.DateOfBirth = request.DateOfBirth;

            await _dbContext.SaveChangesAsync();

            return Ok("Patient Updated Successfully!");
        }

        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            var patient = await _dbContext.Patients.FirstOrDefaultAsync(p => p.Id == id);

            if (patient is null)
                return NotFound();

            _dbContext.Patients.Remove(patient);
            await _dbContext.SaveChangesAsync();

            return Ok("Patient Deleted Successfully!");
        }
    }
}
