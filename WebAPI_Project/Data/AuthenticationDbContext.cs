using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WebAPI_Project.Entities;

namespace WebAPI_Project.Data
{
    /// <summary>
    /// Identity database (users, roles, claims). Kept separate from <see cref="ApplicationDbContext"/>.
    /// </summary>
    public class AuthenticationDbContext : IdentityDbContext<ApplicationUser>
    {
        public AuthenticationDbContext(DbContextOptions<AuthenticationDbContext> options) : base(options)
        {
        }
    }
}
