using Dev1proj.Data;
using Dev1proj.models;

namespace Dev1proj.Helpers
{
    public class DbSeeder
    {
        public static void SeedRoles(WorkforceDbContext context)
        {
            if (!context.Roles.Any())
            {
                context.Roles.AddRange(
                    new Role { Name = "Admin" },
                    new Role { Name = "Manager" },
                    new Role { Name = "Employee" }
                );
                context.SaveChanges();
            }
        }
    }
}
