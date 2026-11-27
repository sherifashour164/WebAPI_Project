namespace WebAPI_Project.Dtos.PatientDtos
{
    public class CreatePatientRequest
    {
        public string Name { get; set; }
        public DateOnly DateOfBirth { get; set; }
    }
}
