using Einherjar.Infrastructure.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Testcontainers.MsSql;

namespace WebPortalIntegrationTests.Infra;

public class CustomWebApplicationFactory
    : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly MsSqlContainer _dbContainer = new MsSqlBuilder().Build();

    public async Task InitializeAsync()
    {
        await _dbContainer.StartAsync();
    }

    public async Task DisposeAsync()
    {
        await _dbContainer.DisposeAsync();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureServices(services =>
        {
            // Remove existing DbContext (SQLite from production)
            var descriptor = services
                .SingleOrDefault(d => d.ServiceType == typeof(DbContextOptions<WarriorDbContext>));

            if (descriptor != null)
                services.Remove(descriptor);

            // Register SQL Server (testcontainer DB)
            services.AddDbContext<WarriorDbContext>(options =>
                options.UseSqlServer(_dbContainer.GetConnectionString()));

            // Build provider so we can run migrations
            var sp = services.BuildServiceProvider();

            using var scope = sp.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<WarriorDbContext>();
            db.Database.Migrate();
        });
    }
}