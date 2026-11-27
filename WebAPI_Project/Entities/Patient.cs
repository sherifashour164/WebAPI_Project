namespace WebAPI_Project.Entities
{
    public class Patient : BaseEntity
    {
        public string Name { get; set; }
        public DateOnly DateOfBirth { get; set; }

        // Many-to-Many with Doctor (through Appointment)
        public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}
