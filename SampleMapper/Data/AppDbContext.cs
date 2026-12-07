using Microsoft.EntityFrameworkCore;

namespace SampleMapper.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<SampleMapper.Models.Employee> Employees { get; set; }
    }
}
