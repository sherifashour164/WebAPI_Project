namespace WebAPI_Project.Dtos.DoctorDtos
{
    /// <summary>
    /// Request body for updating a doctor.
    /// </summary>
    public class UpdateDoctorRequest
    {
        /// <summary>Gets or sets the identifier of the doctor to update.</summary>
        public int Id { get; set; }

        /// <summary>Gets or sets the doctor's full name.</summary>
        public string Name { get; set; }

        /// <summary>Gets or sets the doctor's specialization.</summary>
        public string Specialization { get; set; }
    }
}
