namespace WebAPI_Project.Dtos.DoctorDtos
{
    /// <summary>
    /// Request body for creating a doctor.
    /// </summary>
    public class CreateDoctorRequest
    {
        /// <summary>Gets or sets the doctor's full name.</summary>
        public string Name { get; set; }

        /// <summary>Gets or sets the doctor's specialization.</summary>
        public string Specialization { get; set; }
    }
}
