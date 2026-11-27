namespace WebAPI_Project.Dtos.AppointmentDtos
{
    /// <summary>
    /// Appointment details returned by the appointment endpoints, with the patient and doctor names flattened in.
    /// </summary>
    public class GetAppointmentResponse
    {
        /// <summary>Gets or sets the appointment's unique identifier.</summary>
        public int Id { get; set; }

        /// <summary>Gets or sets the identifier of the patient.</summary>
        public int PatientId { get; set; }

        /// <summary>Gets or sets the patient's full name.</summary>
        public string PatientName { get; set; }

        /// <summary>Gets or sets the identifier of the doctor.</summary>
        public int DoctorId { get; set; }

        /// <summary>Gets or sets the doctor's full name.</summary>
        public string DoctorName { get; set; }

        /// <summary>Gets or sets the doctor's specialization.</summary>
        public string Specialization { get; set; }

        /// <summary>Gets or sets the date and time of the appointment.</summary>
        public DateTime AppointmentDate { get; set; }
    }
}
