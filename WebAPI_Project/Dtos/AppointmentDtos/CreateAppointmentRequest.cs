namespace WebAPI_Project.Dtos.AppointmentDtos
{
    /// <summary>
    /// Request body for booking an appointment.
    /// </summary>
    public class CreateAppointmentRequest
    {
        /// <summary>Gets or sets the identifier of the patient booking the appointment.</summary>
        public int PatientId { get; set; }

        /// <summary>Gets or sets the identifier of the doctor the appointment is with.</summary>
        public int DoctorId { get; set; }

        /// <summary>Gets or sets the date and time of the appointment.</summary>
        public DateTime AppointmentDate { get; set; }
    }
}
