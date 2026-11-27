using System.Text.Json;
using WebAPI_Project.Entities;

namespace WebAPI_Project.Data
{
    public static class StoreContextSeeding
    {
        private static readonly string SeedingPath =
            Path.Combine(AppContext.BaseDirectory, "Data", "Seeding");

        public static async Task SeedAsync(ApplicationDbContext dbContext)
        {
            if (!dbContext.Doctors.Any())
            {
                var doctors = await ReadAsync<Doctor>("Doctors.json");
                if (doctors is not null)
                    await dbContext.Doctors.AddRangeAsync(doctors);
            }

            if (!dbContext.Patients.Any())
            {
                var patients = await ReadAsync<Patient>("Patients.json");
                if (patients is not null)
                    await dbContext.Patients.AddRangeAsync(patients);
            }

            await dbContext.SaveChangesAsync();
        }

        private static async Task<List<T>?> ReadAsync<T>(string fileName)
        {
            var json = await File.ReadAllTextAsync(Path.Combine(SeedingPath, fileName));
            return JsonSerializer.Deserialize<List<T>>(json);
        }
    }
}
