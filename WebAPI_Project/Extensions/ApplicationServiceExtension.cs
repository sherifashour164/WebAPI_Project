using WebAPI_Project.Repositories;
using WebAPI_Project.Services;

namespace WebAPI_Project.Extensions
{
    public static class ApplicationServiceExtension
    {
        public static IServiceCollection AddServices(this IServiceCollection services)
        {
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            services.AddScoped<IDoctorService, DoctorService>();
            return services;
        }
    }
}
