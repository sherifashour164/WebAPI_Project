using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAPI_Project.Data;
using WebAPI_Project.Dtos.AppointmentDtos;
using WebAPI_Project.Entities;

namespace WebAPI_Project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppointmentsController(ApplicationDbContext dbContext, ILogger<AppointmentsController> logger, IMapper mapper) : ControllerBase
    {
        // CRUD (Create, Get All, Get By ID, Update, Delete)

        [HttpGet("GetAllAppointments")]
        public async Task<IActionResult> GetAllAppointments()
        {
            var appointments = await dbContext.Appointments
                .ProjectTo<GetAppointmentResponse>(mapper.ConfigurationProvider)
                .ToListAsync();

            return Ok(appointments);
        }

        [HttpGet("GetById")]
        public async Task<IActionResult> GetById(int id)
        {
            var appointment = await dbContext.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (appointment is null)
            {
                logger.LogWarning("Appointment with ID = {Id} is not found.", id);
                return NotFound($"Appointment with ID = {id} is not found.");
            }

            return Ok(mapper.Map<GetAppointmentResponse>(appointment));
        }

        // All appointments of one patient (Patient -> Doctors side)
        [HttpGet("GetByPatientId")]
        public async Task<IActionResult> GetByPatientId(int patientId)
        {
            var appointments = await dbContext.Appointments
                .Where(a => a.PatientId == patientId)
                .ProjectTo<GetAppointmentResponse>(mapper.ConfigurationProvider)
                .ToListAsync();

            return Ok(appointments);
        }

        // All appointments of one doctor (Doctor -> Patients side)
        [HttpGet("GetByDoctorId")]
        public async Task<IActionResult> GetByDoctorId(int doctorId)
        {
            var appointments = await dbContext.Appointments
                .Where(a => a.DoctorId == doctorId)
                .ProjectTo<GetAppointmentResponse>(mapper.ConfigurationProvider)
                .ToListAsync();

            return Ok(appointments);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateAppointmentRequest request)
        {
            var patientExists = await dbContext.Patients.AnyAsync(p => p.Id == request.PatientId);
            if (!patientExists)
                return NotFound($"Patient with ID = {request.PatientId} is not found.");

            var doctorExists = await dbContext.Doctors.AnyAsync(d => d.Id == request.DoctorId);
            if (!doctorExists)
                return NotFound($"Doctor with ID = {request.DoctorId} is not found.");

            var appointment = mapper.Map<Appointment>(request);

            await dbContext.Appointments.AddAsync(appointment);
            await dbContext.SaveChangesAsync();

            return Created();
        }

        [HttpPut]
        public async Task<IActionResult> Update(UpdateAppointmentRequest request)
        {
            var appointment = await dbContext.Appointments.FirstOrDefaultAsync(a => a.Id == request.Id);

            if (appointment is null)
                return NotFound();

            var patientExists = await dbContext.Patients.AnyAsync(p => p.Id == request.PatientId);
            if (!patientExists)
                return NotFound($"Patient with ID = {request.PatientId} is not found.");

            var doctorExists = await dbContext.Doctors.AnyAsync(d => d.Id == request.DoctorId);
            if (!doctorExists)
                return NotFound($"Doctor with ID = {request.DoctorId} is not found.");

            appointment.PatientId = request.PatientId;
            appointment.DoctorId = request.DoctorId;
            appointment.AppointmentDate = request.AppointmentDate;

            await dbContext.SaveChangesAsync();

            return Ok("Appointment Updated Successfully!");
        }

        // Soft delete
        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            var appointment = await dbContext.Appointments.FirstOrDefaultAsync(a => a.Id == id);

            if (appointment is null)
                return NotFound();

            appointment.IsDeleted = true;
            await dbContext.SaveChangesAsync();

            return Ok("Appointment Deleted Successfully!");
        }
    }
}
