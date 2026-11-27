namespace WebAPI_Project.Dtos.PatientDtos
{
    /// <summary>
    /// Patient details returned by the patient endpoints.
    /// </summary>
    public class GetPatientResponse
    {
        /// <summary>Gets or sets the patient's unique identifier.</summary>
        public int Id { get; set; }

        /// <summary>Gets or sets the patient's full name.</summary>
        public string Name { get; set; }

        /// <summary>Gets or sets the patient's date of birth.</summary>
        public DateOnly DateOfBirth { get; set; }
    }
}
