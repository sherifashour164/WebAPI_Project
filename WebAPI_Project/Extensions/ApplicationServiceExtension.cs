using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using WebAPI_Project.Data;
using WebAPI_Project.Entities;
using WebAPI_Project.Filters;
using WebAPI_Project.Helper;
using WebAPI_Project.Middlewares;
using WebAPI_Project.Repositories;
using WebAPI_Project.Services;

namespace WebAPI_Project.Extensions
{
    /// <summary>
    /// Wires up every service the application needs, grouped by session.
    /// </summary>
    public static class ApplicationServiceExtension
    {
        /// <summary>
        /// Name of the CORS policy defined here. Program.cs uses it to add the policy to the pipeline.
        /// </summary>
        public const string CorsPolicyName = "ConfigurationOrigins";

        /// <summary>
        /// Registers the database context, AutoMapper, repositories, services, filters and CORS.
        /// </summary>
        /// <param name="services">The service collection to add to.</param>
        /// <param name="configuration">Application configuration, used for the connection string and allowed origins.</param>
        /// <returns>The same service collection, for chaining.</returns>
        public static IServiceCollection AddServices(this IServiceCollection services, IConfiguration configuration)
        {
            #region Session 01 - Swagger and the database context
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen(options =>
            {
                // Pull the /// comments into the Swagger UI.
                var xmlFile = $"{typeof(ApplicationServiceExtension).Assembly.GetName().Name}.xml";
                var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);

                if (File.Exists(xmlPath))
                    options.IncludeXmlComments(xmlPath);
            });

            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultSqlConnection")));
            #endregion

            #region Session 02 - AutoMapper
            services.AddAutoMapper(cfg =>
            {
                cfg.AddProfile<DoctorProfile>();
                cfg.AddProfile<PatientProfile>();
                cfg.AddProfile<AppointmentProfile>();
            });
            #endregion

            #region Session 03 - Repositories and services
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            services.AddScoped<IDoctorService, DoctorService>();
            #endregion

            #region Session 04 - Middlewares, filters and CORS
            services.AddTransient<RequestIdHeaderMiddleware>();

            services.AddScoped<ActionExecutionLoggingFilter>();
            services.AddScoped<ActionTimingFilter>();
            services.AddScoped<ExceptionHandlingFilter>();

            var corsOrigins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];

            services.AddCors(options =>
                options.AddPolicy(CorsPolicyName, policy =>
                {
                    if (corsOrigins.Length > 0)
                        policy.WithOrigins(corsOrigins);

                    // Credentials stay disabled; only explicitly configured origins get browser access.
                    policy.AllowAnyHeader().AllowAnyMethod();
                }));
            #endregion

            #region Session 05 - Authentication (Identity + JWT)
            services.AddDbContext<AuthenticationDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("AuthenticationConnection")));

            services.AddIdentity<ApplicationUser, IdentityRole>()
                .AddEntityFrameworkStores<AuthenticationDbContext>()
                .AddDefaultTokenProviders();

            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = configuration["Jwt:Issuer"],
                    ValidAudience = configuration["Jwt:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!))
                };
            });

            services.AddScoped<IJwtService, JwtService>();
            #endregion

            return services;
        }
    }
}
