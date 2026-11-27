namespace WebAPI_Project.Dtos.PatientDtos
{
    public class GetPatientResponse
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateOnly DateOfBirth { get; set; }
    }
}
