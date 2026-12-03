using Einherjar.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using WebPortal.Handlers;
using WebPortal.Models;
using WebPortal.Services;
using WebPortalIntegrationTests.Infra;

namespace WebPortalIntegrationTests.WarriorServiceIntegrationTests;

// ============================================================================
// STEG 2 – INTEGRATIONSTESTER: handler + service + EF Core + riktig SQL Server
// ----------------------------------------------------------------------------
// Kör:  dotnet test WebPortalIntegrationTests
// ============================================================================
public class ServiceIntegrationTests : IClassFixture<CustomWebApplicationFactory> /* , IAsyncLifetime */   // <- 2.2: ta bort /* */
{
    private readonly CustomWebApplicationFactory _factory;

    public ServiceIntegrationTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    // Vi hämtar handlern från appens EGEN DI-container: samma koppling som i produktion.
    private (IServiceScope Scope, IWarriorHandler Handler) CreateHandler()
    {
        var scope = _factory.Services.CreateScope();
        return (scope, scope.ServiceProvider.GetRequiredService<IWarriorHandler>());
    }

    // ---- 2.2 Testisolering ---------------------------------------------------
    // Alla tester i klassen delar EN databas. Utan städning beror utfallet på
    // i vilken ordning testerna körs (prova: kommentera bort IAsyncLifetime ovan).
    // xUnit kör InitializeAsync före VARJE test i klassen.
    // public async Task InitializeAsync()
    // {
        // using var scope = _factory.Services.CreateScope();
        // var db = scope.ServiceProvider.GetRequiredService<WarriorDbContext>();
        // await db.Warriors.ExecuteDeleteAsync();
    // }

    // public Task DisposeAsync() => Task.CompletedTask;

    // ---- 2.1 Första integrationstesterna ------------------------------------
    [Fact]
    public async Task GetWarriorsAsync_ReturnsEmptyList_WhenNoWarriors()
    {
        var (scope, sut) = CreateHandler();
        using (scope)
        {
            var result = await sut.GetWarriorsAsync();

            Assert.NotNull(result);
            Assert.Empty(result);
        }
    }

    [Fact]
    public async Task CreateWarriorAsync_ReturnsWarrior_WithDatabaseGeneratedId()
    {
        var (scope, sut) = CreateHandler();
        using (scope)
        {
            var created = await sut.CreateWarriorAsync(
                new Warrior { Name = "Test Warrior", Email = "test@valhalla.se", PhoneNumber = "0123456789" });

            Assert.True(created.Id > 0);   // IDENTITY-kolumnen i SQL Server gav ett id
        }
    }

    // ---- 2.3 Rundresa: skriv i ett scope, läs i ett annat --------------------
    // Ett nytt scope = en ny DbContext utan cache. Det vi läser kommer alltså
    // verkligen från databasen, inte från EF:s minne.
    // [Fact]
    // public async Task UpdateWarriorAsync_PersistsChanges_ToDatabase()
    // {
        // int id;
        // var (writeScope, writer) = CreateHandler();
        // using (writeScope)
        // {
            // var created = await writer.CreateWarriorAsync(
                // new Warrior { Name = "Björn", Email = "bjorn@valhalla.se", PhoneNumber = "1" });
            // id = created.Id;

            // created.Name = "Björn Järnsida";
            // await writer.UpdateWarriorAsync(created);
        // }

        // var (readScope, reader) = CreateHandler();
        // using (readScope)
        // {
            // var fromDb = await reader.GetWarriorByIdAsync(id);

            // Assert.NotNull(fromDb);
            // Assert.Equal("Björn Järnsida", fromDb.Name);
        // }
    // }

    // [Fact]
    // public async Task DeleteWarriorAsync_RemovesRow_AndSecondDeleteReturnsFalse()
    // {
        // var (scope, sut) = CreateHandler();
        // using (scope)
        // {
            // var created = await sut.CreateWarriorAsync(
                // new Warrior { Name = "Ivar", Email = "ivar@valhalla.se", PhoneNumber = "2" });

            // Assert.True(await sut.DeleteWarriorAsync(created.Id));
            // Assert.False(await sut.DeleteWarriorAsync(created.Id));
            // Assert.Empty(await sut.GetWarriorsAsync());
        // }
    // }

    // ---- 2.4 Riktig databas = riktigt beteende -------------------------------
    // Exakt samma fråga som i steg 1.4 – men nu mot SQL Server.
    // Kollationen är skiftlägesokänslig, så träffen HITTAS. InMemory sa motsatsen.
    // [Fact]
    // public async Task SqlServer_EmailSearch_IsCaseInsensitive()
    // {
        // using var scope = _factory.Services.CreateScope();
        // var db = scope.ServiceProvider.GetRequiredService<WarriorDbContext>();
        // db.Warriors.Add(new Warrior { Name = "Ragnar", Email = "ragnar@valhalla.se", PhoneNumber = "3" });
        // await db.SaveChangesAsync();

        // var hit = await db.Warriors.FirstOrDefaultAsync(w => w.Email == "RAGNAR@VALHALLA.SE");

        // Assert.NotNull(hit);
    // }
}
