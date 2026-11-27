namespace WebAPI_Project.Dtos.PatientDtos
{
    /// <summary>
    /// Request body for updating a patient.
    /// </summary>
    public class UpdatePatientRequest
    {
        /// <summary>Gets or sets the identifier of the patient to update.</summary>
        public int Id { get; set; }

        /// <summary>Gets or sets the patient's full name.</summary>
        public string Name { get; set; }

        /// <summary>Gets or sets the patient's date of birth.</summary>
        public DateOnly DateOfBirth { get; set; }
    }
}
