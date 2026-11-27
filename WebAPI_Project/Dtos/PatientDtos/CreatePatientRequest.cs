namespace WebAPI_Project.Dtos.PatientDtos
{
    /// <summary>
    /// Request body for creating a patient.
    /// </summary>
    public class CreatePatientRequest
    {
        /// <summary>Gets or sets the patient's full name.</summary>
        public string Name { get; set; }

        /// <summary>Gets or sets the patient's date of birth.</summary>
        public DateOnly DateOfBirth { get; set; }
    }
}
