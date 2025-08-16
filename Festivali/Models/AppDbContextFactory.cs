using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Festivali.Models
{
    public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>

    {
        public AppDbContext CreateDbContext(string[] args)
        {
            // Učitaj konfiguraciju iz appsettings.json
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory()) // važno!
                .AddJsonFile("appsettings.json")
                .Build();

            // Uzmi konekcioni string iz konfiguracije
            var connectionString = configuration.GetConnectionString("AppConnectionString");

            // Napravi opcije za DbContext
            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
            optionsBuilder.UseSqlServer(connectionString);

            return new AppDbContext(optionsBuilder.Options);
        }
    }
    
}
