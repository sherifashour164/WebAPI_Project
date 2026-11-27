using WebAPI_Project.Entities;

namespace WebAPI_Project.Services
{
    public interface IJwtService
    {
        /// <summary>
        /// Builds a signed JWT for the given user.
        /// </summary>
        string GenerateToken(ApplicationUser user);
    }
}
