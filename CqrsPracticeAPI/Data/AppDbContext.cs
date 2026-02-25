using Microsoft.EntityFrameworkCore;
using CqrsPracticeAPI.Models;

namespace CqrsPracticeAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Employee> Employees { get; set; }
    }
}
