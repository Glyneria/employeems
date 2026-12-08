using Microsoft.EntityFrameworkCore;

namespace EmployeeManagerApp.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<EmployeeManagerApp.Models.Employee> Employee { get; set; }
    }
}
