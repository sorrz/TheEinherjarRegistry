using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace Einherjar.Infrastructure.Data
{
    public class WarriorDbContextFactory : IDesignTimeDbContextFactory<WarriorDbContext>
    {
        public WarriorDbContext CreateDbContext(string[] args)
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .Build();

            var optionsBuilder = new DbContextOptionsBuilder<WarriorDbContext>();
            var connectionString = configuration.GetConnectionString("WarriorDb");
            optionsBuilder.UseSqlServer(connectionString);

            return new WarriorDbContext(optionsBuilder.Options);
        }
    }
}