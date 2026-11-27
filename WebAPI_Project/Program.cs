using Microsoft.EntityFrameworkCore;
using WebAPI_Project.Data;
using WebAPI_Project.Extensions;
using WebAPI_Project.Middlewares;

namespace WebAPI_Project
{
    /// <summary>
    /// Application entry point: builds the service container and the HTTP pipeline.
    /// </summary>
    public class Program
    {
        /// <summary>
        /// Configures and runs the web application.
        /// </summary>
        /// <param name="args">Command-line arguments.</param>
        /// <returns>A task that completes when the application shuts down.</returns>
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers();
            builder.Services.AddServices(builder.Configuration);

            var app = builder.Build();

            #region Session 02 - Migration and seeding
            using (var scope = app.Services.CreateScope())
            {
                var services = scope.ServiceProvider;
                var logger = services.GetRequiredService<ILoggerFactory>().CreateLogger<Program>();

                try
                {
                    var dbContext = services.GetRequiredService<ApplicationDbContext>();
                    await dbContext.Database.MigrateAsync();
                    await StoreContextSeeding.SeedAsync(dbContext);

                    // Identity tables live in their own database.
                    var authDbContext = services.GetRequiredService<AuthenticationDbContext>();
                    await authDbContext.Database.MigrateAsync();
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "An error occurred while migrating or seeding the database.");
                }
            }
            #endregion

            #region Session 04 - Middlewares
            // The exception boundary goes first so it wraps every middleware after it.
            app.UseMiddleware<ExceptionHandlingMiddleware>();
            app.UseMiddleware<RequestTimingMiddleware>();
            app.UseMiddleware<RequestIdHeaderMiddleware>();
            app.UseMiddleware<RateLimitingMiddleware>();
            #endregion

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            // Must sit between routing and authorization for the policy to apply to endpoints.
            app.UseCors(ApplicationServiceExtension.CorsPolicyName);

            // Authentication must run before authorization so [Authorize] can see the user.
            app.UseAuthentication();
            app.UseAuthorization();
            app.MapControllers();

            await app.RunAsync();
        }
    }
}
