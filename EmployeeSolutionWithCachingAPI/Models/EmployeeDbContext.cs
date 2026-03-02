using Microsoft.EntityFrameworkCore;

namespace EmployeeSolutionWithCachingAPI.Models
{
    public class EmployeeDbContext : DbContext
    {
        public EmployeeDbContext()
        {

        }
        public EmployeeDbContext(DbContextOptions<EmployeeDbContext> options) : base(options) { }
        public virtual DbSet<Employee> Employees { get; set; }
    }
    
}
