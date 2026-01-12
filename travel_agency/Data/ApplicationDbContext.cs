using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace travel_agency.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Models.Team> Teams { get; set; }
        public DbSet<Models.Tours> Tours { get; set; }
        public DbSet<Models.Application> Application { get; set; }
    }
}
