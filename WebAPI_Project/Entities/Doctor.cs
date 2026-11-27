namespace WebAPI_Project.Entities
{
    public class Doctor : BaseEntity
    {
        public string Name { get; set; }
        public string Specialization { get; set; }

        // Many-to-Many with Patient (through Appointment)
        public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}
