using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace SampleMapper.Data
{
    public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
            {
                string projectRoot;

                // Try to get from environment variable first (most reliable)
                var envPath = Environment.GetEnvironmentVariable("ASPNETCORE_CONTENTROOT");
                if (!string.IsNullOrEmpty(envPath))
                {
                    projectRoot = envPath;
                }
                else
                {
                    // Fallback: navigate from assembly location
                    var basePath = AppContext.BaseDirectory;
                    projectRoot = Path.Combine(basePath, "..\\..\\..\\SampleMapper\\");
                    projectRoot = Path.GetFullPath(projectRoot);
                }

                var configuration = new ConfigurationBuilder()
                    .SetBasePath(projectRoot)
                    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                    .Build();

                var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
                optionsBuilder.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));

                return new AppDbContext(optionsBuilder.Options);
            }
    }
}
