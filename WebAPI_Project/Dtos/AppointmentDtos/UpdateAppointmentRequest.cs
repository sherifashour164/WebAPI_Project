namespace WebAPI_Project.Dtos.AppointmentDtos
{
    /// <summary>
    /// Request body for moving an existing appointment.
    /// </summary>
    public class UpdateAppointmentRequest
    {
        /// <summary>Gets or sets the identifier of the appointment to update.</summary>
        public int Id { get; set; }

        /// <summary>Gets or sets the identifier of the patient booking the appointment.</summary>
        public int PatientId { get; set; }

        /// <summary>Gets or sets the identifier of the doctor the appointment is with.</summary>
        public int DoctorId { get; set; }

        /// <summary>Gets or sets the date and time of the appointment.</summary>
        public DateTime AppointmentDate { get; set; }
    }
}
