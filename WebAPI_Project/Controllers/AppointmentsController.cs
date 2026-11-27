using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using WebAPI_Project.Data;
using WebAPI_Project.Dtos.AppointmentDtos;
using WebAPI_Project.Entities;
using WebAPI_Project.Filters;

namespace WebAPI_Project.Controllers
{
    /// <summary>
    /// CRUD endpoints for appointments, the join between a patient and a doctor.
    /// </summary>
    /// <remarks>
    /// Every action returns JSON. Failures are either a validation problem, a not-found result or
    /// a problem-details payload produced by the exception handling filter.
    /// </remarks>
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    [Produces("application/json")]
    [ServiceFilter(typeof(ExceptionHandlingFilter))]
    public class AppointmentsController(ApplicationDbContext dbContext, ILogger<AppointmentsController> logger, IMapper mapper) : ControllerBase
    {
        /// <summary>
        /// Returns every appointment with its patient and doctor names.
        /// </summary>
        /// <returns>The full list of appointments.</returns>
        /// <response code="200">The list was returned, possibly empty.</response>
        /// <response code="500">An unexpected server error occurred.</response>
        [HttpGet("GetAllAppointments")]
        [ServiceFilter(typeof(ActionExecutionLoggingFilter))]
        [ProducesResponseType(typeof(IEnumerable<GetAppointmentResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAllAppointments()
        {
            var appointments = await dbContext.Appointments
                .ProjectTo<GetAppointmentResponse>(mapper.ConfigurationProvider)
                .ToListAsync();

            return Ok(appointments);
        }

        /// <summary>
        /// Retrieves a single appointment, including its patient and doctor.
        /// </summary>
        /// <param name="id">The identifier of the appointment to retrieve.</param>
        /// <returns>The appointment, or a message describing why it was not found.</returns>
        /// <response code="200">The appointment was found.</response>
        /// <response code="400">The identifier is missing or invalid.</response>
        /// <response code="404">No appointment exists with the specified identifier.</response>
        /// <response code="500">An unexpected server error occurred.</response>
        [HttpGet("GetById")]
        [ServiceFilter(typeof(ActionTimingFilter))]
        [ProducesResponseType(typeof(GetAppointmentResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetById([FromQuery, BindRequired] int id)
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

        /// <summary>
        /// Returns every appointment booked by one patient (the patient-to-doctors side).
        /// </summary>
        /// <param name="patientId">The identifier of the patient.</param>
        /// <returns>The patient's appointments.</returns>
        /// <response code="200">The list was returned, possibly empty.</response>
        /// <response code="400">The identifier is missing or invalid.</response>
        /// <response code="500">An unexpected server error occurred.</response>
        [HttpGet("GetByPatientId")]
        [ProducesResponseType(typeof(IEnumerable<GetAppointmentResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetByPatientId([FromQuery, BindRequired] int patientId)
        {
            var appointments = await dbContext.Appointments
                .Where(a => a.PatientId == patientId)
                .ProjectTo<GetAppointmentResponse>(mapper.ConfigurationProvider)
                .ToListAsync();

            return Ok(appointments);
        }

        /// <summary>
        /// Returns every appointment booked with one doctor (the doctor-to-patients side).
        /// </summary>
        /// <param name="doctorId">The identifier of the doctor.</param>
        /// <returns>The doctor's appointments.</returns>
        /// <response code="200">The list was returned, possibly empty.</response>
        /// <response code="400">The identifier is missing or invalid.</response>
        /// <response code="500">An unexpected server error occurred.</response>
        [HttpGet("GetByDoctorId")]
        [ProducesResponseType(typeof(IEnumerable<GetAppointmentResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetByDoctorId([FromQuery, BindRequired] int doctorId)
        {
            var appointments = await dbContext.Appointments
                .Where(a => a.DoctorId == doctorId)
                .ProjectTo<GetAppointmentResponse>(mapper.ConfigurationProvider)
                .ToListAsync();

            return Ok(appointments);
        }

        /// <summary>
        /// Books an appointment after checking that both the patient and the doctor exist.
        /// </summary>
        /// <param name="request">The appointment to create.</param>
        /// <returns>201 when the appointment was stored.</returns>
        /// <response code="201">The appointment was created.</response>
        /// <response code="400">The request body is missing or invalid.</response>
        /// <response code="404">The patient or the doctor does not exist.</response>
        /// <response code="500">An unexpected server error occurred.</response>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Create([FromBody] CreateAppointmentRequest request)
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

        /// <summary>
        /// Moves an existing appointment to a different patient, doctor or time.
        /// </summary>
        /// <param name="request">The appointment to update, including its identifier.</param>
        /// <returns>200 when the appointment was updated.</returns>
        /// <response code="200">The appointment was updated.</response>
        /// <response code="400">The request body is missing or invalid.</response>
        /// <response code="404">The appointment, the patient or the doctor does not exist.</response>
        /// <response code="500">An unexpected server error occurred.</response>
        [HttpPut]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Update([FromBody] UpdateAppointmentRequest request)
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

        /// <summary>
        /// Soft-deletes an appointment. The row stays in the database and the global query filter hides it.
        /// </summary>
        /// <param name="id">The identifier of the appointment to delete.</param>
        /// <returns>200 when the appointment was marked as deleted.</returns>
        /// <response code="200">The appointment was soft-deleted.</response>
        /// <response code="400">The identifier is missing or invalid.</response>
        /// <response code="404">No appointment exists with the specified identifier.</response>
        /// <response code="500">An unexpected server error occurred.</response>
        [HttpDelete]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Delete([FromQuery, BindRequired] int id)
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
