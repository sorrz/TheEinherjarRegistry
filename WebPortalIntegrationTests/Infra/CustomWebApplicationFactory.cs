using Einherjar.Infrastructure.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Testcontainers.MsSql;

namespace WebPortalIntegrationTests.Infra;

// ============================================================================
// STEG 2 – INTEGRATIONSTESTER: infrastrukturen
// ----------------------------------------------------------------------------
// 1. Testcontainers startar en RIKTIG SQL Server i Docker (en per testklass).
// 2. WebApplicationFactory startar HELA WebPortal i minnet (Program.cs, DI,
//    middleware) – men vi byter ut anslutningssträngen mot containern.
// 3. Migreringarna körs mot den tomma databasen, precis som i en riktig miljö.
//
// Kräver att Docker Desktop är igång.
// ============================================================================
public class CustomWebApplicationFactory
    : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly MsSqlContainer _dbContainer = new MsSqlBuilder().Build();

    // xUnit anropar detta EN gång innan testklassens första test.
    public async Task InitializeAsync()
    {
        await _dbContainer.StartAsync();
    }

    // ... och detta efter klassens sista test: containern och webbappen städas bort.
    async Task IAsyncLifetime.DisposeAsync()
    {
        await _dbContainer.DisposeAsync();
        await base.DisposeAsync();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // "Testing" gör att Program.cs hoppar över seed-datan.
        builder.UseEnvironment("Testing");

        builder.ConfigureServices(services =>
        {
            // Ta bort appens egen DbContext-registrering (SQL Server på "Server=.")
            var descriptor = services
                .SingleOrDefault(d => d.ServiceType == typeof(DbContextOptions<WarriorDbContext>));

            if (descriptor != null)
                services.Remove(descriptor);

            // ... och registrera en som pekar på testcontainern.
            services.AddDbContext<WarriorDbContext>(options =>
                options.UseSqlServer(_dbContainer.GetConnectionString()));

            // Kör migreringarna (genväg: en egen ServiceProvider bara för detta).
            var sp = services.BuildServiceProvider();

            using var scope = sp.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<WarriorDbContext>();
            db.Database.Migrate();
        });
    }
}
