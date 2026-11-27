using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAPI_Project.Data;
using WebAPI_Project.Dtos.AppointmentDtos;
using WebAPI_Project.Entities;

namespace WebAPI_Project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppointmentsController : ControllerBase
    {
        private readonly ApplicationDbContext _dbContext;

        public AppointmentsController(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        // CRUD (Create, Get All, Get By ID, Update, Delete)

        [HttpGet("GetAllAppointments")]
        public async Task<IActionResult> GetAllAppointments()
        {
            var appointments = await _dbContext.Appointments
                .Select(a => new GetAppointmentResponse
                {
                    Id = a.Id,
                    PatientId = a.PatientId,
                    PatientName = a.Patient.Name,
                    DoctorId = a.DoctorId,
                    DoctorName = a.Doctor.Name,
                    Specialization = a.Doctor.Specialization,
                    AppointmentDate = a.AppointmentDate
                })
                .ToListAsync();

            return Ok(appointments);
        }

        [HttpGet("GetById")]
        public async Task<IActionResult> GetById(int id)
        {
            var appointment = await _dbContext.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (appointment is null)
                return NotFound($"Appointment with ID = {id} is not found.");

            var response = new GetAppointmentResponse
            {
                Id = appointment.Id,
                PatientId = appointment.PatientId,
                PatientName = appointment.Patient.Name,
                DoctorId = appointment.DoctorId,
                DoctorName = appointment.Doctor.Name,
                Specialization = appointment.Doctor.Specialization,
                AppointmentDate = appointment.AppointmentDate
            };

            return Ok(response);
        }

        // All appointments of one patient (Patient -> Doctors side)
        [HttpGet("GetByPatientId")]
        public async Task<IActionResult> GetByPatientId(int patientId)
        {
            var appointments = await _dbContext.Appointments
                .Where(a => a.PatientId == patientId)
                .Select(a => new GetAppointmentResponse
                {
                    Id = a.Id,
                    PatientId = a.PatientId,
                    PatientName = a.Patient.Name,
                    DoctorId = a.DoctorId,
                    DoctorName = a.Doctor.Name,
                    Specialization = a.Doctor.Specialization,
                    AppointmentDate = a.AppointmentDate
                })
                .ToListAsync();

            return Ok(appointments);
        }

        // All appointments of one doctor (Doctor -> Patients side)
        [HttpGet("GetByDoctorId")]
        public async Task<IActionResult> GetByDoctorId(int doctorId)
        {
            var appointments = await _dbContext.Appointments
                .Where(a => a.DoctorId == doctorId)
                .Select(a => new GetAppointmentResponse
                {
                    Id = a.Id,
                    PatientId = a.PatientId,
                    PatientName = a.Patient.Name,
                    DoctorId = a.DoctorId,
                    DoctorName = a.Doctor.Name,
                    Specialization = a.Doctor.Specialization,
                    AppointmentDate = a.AppointmentDate
                })
                .ToListAsync();

            return Ok(appointments);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateAppointmentRequest request)
        {
            var patientExists = await _dbContext.Patients.AnyAsync(p => p.Id == request.PatientId);
            if (!patientExists)
                return NotFound($"Patient with ID = {request.PatientId} is not found.");

            var doctorExists = await _dbContext.Doctors.AnyAsync(d => d.Id == request.DoctorId);
            if (!doctorExists)
                return NotFound($"Doctor with ID = {request.DoctorId} is not found.");

            var appointment = new Appointment
            {
                PatientId = request.PatientId,
                DoctorId = request.DoctorId,
                AppointmentDate = request.AppointmentDate
            };

            await _dbContext.Appointments.AddAsync(appointment);
            await _dbContext.SaveChangesAsync();

            return Created();
        }

        [HttpPut]
        public async Task<IActionResult> Update(UpdateAppointmentRequest request)
        {
            var appointment = await _dbContext.Appointments.FirstOrDefaultAsync(a => a.Id == request.Id);

            if (appointment is null)
                return NotFound();

            var patientExists = await _dbContext.Patients.AnyAsync(p => p.Id == request.PatientId);
            if (!patientExists)
                return NotFound($"Patient with ID = {request.PatientId} is not found.");

            var doctorExists = await _dbContext.Doctors.AnyAsync(d => d.Id == request.DoctorId);
            if (!doctorExists)
                return NotFound($"Doctor with ID = {request.DoctorId} is not found.");

            appointment.PatientId = request.PatientId;
            appointment.DoctorId = request.DoctorId;
            appointment.AppointmentDate = request.AppointmentDate;

            await _dbContext.SaveChangesAsync();

            return Ok("Appointment Updated Successfully!");
        }

        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            var appointment = await _dbContext.Appointments.FirstOrDefaultAsync(a => a.Id == id);

            if (appointment is null)
                return NotFound();

            _dbContext.Appointments.Remove(appointment);
            await _dbContext.SaveChangesAsync();

            return Ok("Appointment Deleted Successfully!");
        }
    }
}
