namespace WebAPI_Project.Dtos.DoctorDtos
{
    /// <summary>
    /// Doctor details returned by the doctor endpoints.
    /// </summary>
    public class GetDoctorResponse
    {
        /// <summary>Gets or sets the doctor's unique identifier.</summary>
        public int Id { get; set; }

        /// <summary>Gets or sets the doctor's full name.</summary>
        public string Name { get; set; }

        /// <summary>Gets or sets the doctor's specialization.</summary>
        public string Specialization { get; set; }
    }
}
