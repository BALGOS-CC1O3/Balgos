using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Framework
{
    public class BalgosDbContextFactory : IDesignTimeDbContextFactory<BalgosDbContext>
    {
        private readonly string? _connectionString;

        public BalgosDbContextFactory()
        {
        }

        public BalgosDbContextFactory(string connectionString)
        {
            _connectionString = connectionString;
        }

        public BalgosDbContext CreateDbContext(string[]? args = null)
        {
            var optionsBuilder = new DbContextOptionsBuilder<BalgosDbContext>();

            if (!string.IsNullOrEmpty(_connectionString))
            {
                optionsBuilder.UseSqlServer(_connectionString);
            }
            else
            {
                var configuration = new ConfigurationBuilder()
                    .SetBasePath(Directory.GetCurrentDirectory())
                    .AddJsonFile("appsettings.json", optional: true)
                    .Build();

                var connectionString = configuration.GetConnectionString("DefaultConnection") 
                    ?? "Server=(localdb)\\mssqllocaldb;Database=BalgosDb;Trusted_Connection=True;MultipleActiveResultSets=true";
                
                optionsBuilder.UseSqlServer(connectionString);
            }

            return new BalgosDbContext(optionsBuilder.Options);
        }
    }
}
