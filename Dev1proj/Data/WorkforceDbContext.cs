using Dev1proj.models;
using Microsoft.EntityFrameworkCore;
namespace Dev1proj.Data
{
    public class WorkforceDbContext: DbContext
    {
        public WorkforceDbContext(DbContextOptions<WorkforceDbContext> options) : base(options)
        {
        }
        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<EmployeeProfile> EmployeeProfiles { get; set; }
        public DbSet<Availability> Availabilities { get; set; }
    }
}
