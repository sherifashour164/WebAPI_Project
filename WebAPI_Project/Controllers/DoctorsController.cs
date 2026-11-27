using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAPI_Project.Data;
using WebAPI_Project.Dtos.DoctorDtos;
using WebAPI_Project    .Entities;

namespace WebAPI_Project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DoctorsController : ControllerBase
    {
        private readonly ApplicationDbContext _dbContext;

        public DoctorsController(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        // CRUD (Create, Get All, Get By ID, Update, Delete)

        [HttpGet("GetAllDoctors")]
        public async Task<IActionResult> GetAllDoctors()
        {
            var doctors = await _dbContext.Doctors
                .Select(d => new GetDoctorResponse
                {
                    Id = d.Id,
                    Name = d.Name,
                    Specialization = d.Specialization
                })
                .ToListAsync();

            return Ok(doctors);
        }

        [HttpGet("GetById")]
        public async Task<IActionResult> GetById(int id)
        {
            var doctor = await _dbContext.Doctors.FirstOrDefaultAsync(d => d.Id == id);

            if (doctor is null)
                return NotFound($"Doctor with ID = {id} is not found.");

            var response = new GetDoctorResponse
            {
                Id = doctor.Id,
                Name = doctor.Name,
                Specialization = doctor.Specialization
            };

            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateDoctorRequest request)
        {
            var doctor = new Doctor
            {
                Name = request.Name,
                Specialization = request.Specialization
            };

            await _dbContext.Doctors.AddAsync(doctor);
            await _dbContext.SaveChangesAsync();

            return Created();
        }

        [HttpPut]
        public async Task<IActionResult> Update(UpdateDoctorRequest request)
        {
            var doctor = await _dbContext.Doctors.FirstOrDefaultAsync(d => d.Id == request.Id);

            if (doctor is null)
                return NotFound();

            doctor.Name = request.Name;
            doctor.Specialization = request.Specialization;

            await _dbContext.SaveChangesAsync();

            return Ok("Doctor Updated Successfully!");
        }

        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            var doctor = await _dbContext.Doctors.FirstOrDefaultAsync(d => d.Id == id);

            if (doctor is null)
                return NotFound();

            _dbContext.Doctors.Remove(doctor);
            await _dbContext.SaveChangesAsync();

            return Ok("Doctor Deleted Successfully!");
        }
    }
}
