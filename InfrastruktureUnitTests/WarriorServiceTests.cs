using Einherjar.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using WebPortal.Models;
using WebPortal.Services;

namespace InfrastruktureUnitTests;

// ============================================================================
// STEG 1 – ENHETSTESTER (snabbgenomgång)
// ----------------------------------------------------------------------------
// Vi testar WarriorService isolerat. Den riktiga databasen ersätts av
// EF Core InMemory: blixtsnabbt och ingen Docker, men det är INTE en riktig
// databas (se steg 1.4 och jämför med steg 2.4).
//
// Kör:  dotnet test InfrastruktureUnitTests
// ============================================================================
public class WarriorServiceTests
{
    // Ny, tom databas per test (unikt namn) = testerna påverkar inte varandra.
    private static WarriorDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<WarriorDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new WarriorDbContext(options);
    }

    private static Warrior NewWarrior(string name = "Ragnar") => new()
    {
        Name = name,
        Email = $"{name.ToLowerInvariant()}@valhalla.se",
        PhoneNumber = "070-123 45 67"
    };

    // ---- 1.1 Arrange – Act – Assert -----------------------------------------
    [Fact]
    public async Task CreateAsync_SavesWarrior_AndGivesItAnId()
    {
        // Arrange
        await using var context = CreateContext();
        var sut = new WarriorService(context);   // sut = "system under test"

        // Act
        var created = await sut.CreateAsync(NewWarrior());

        // Assert
        Assert.True(created.Id > 0);
        Assert.Single(context.Warriors);
    }

    // ---- 1.2 Kantfall: uppdatera något som inte finns -----------------------
    // [Fact]
    // public async Task UpdateAsync_ReturnsNull_WhenWarriorDoesNotExist()
    // {
        // await using var context = CreateContext();
        // var sut = new WarriorService(context);

        // var result = await sut.UpdateAsync(new Warrior { Id = 42, Name = "Ingen", Email = "-", PhoneNumber = "-" });

        // Assert.Null(result);
    // }

    // ---- 1.3 [Theory]: samma test, flera indata -----------------------------
    // [Theory]
    // [InlineData(0)]
    // [InlineData(-1)]
    // [InlineData(999)]
    // public async Task DeleteAsync_ReturnsFalse_WhenIdDoesNotExist(int id)
    // {
        // await using var context = CreateContext();
        // var sut = new WarriorService(context);
        // await sut.CreateAsync(NewWarrior());

        // var deleted = await sut.DeleteAsync(id);

        // Assert.False(deleted);
        // Assert.Single(context.Warriors);   // inget annat försvann
    // }

    // ---- 1.4 Varning: InMemory beter sig inte som SQL Server ----------------
    // InMemory jämför strängar som C# gör (skiftlägeskänsligt).
    // SQL Server (standard-kollation *_CI_AS) gör det INTE.
    // Exakt samma fråga ger olika svar – se steg 2.4 mot en riktig SQL Server.
    // [Fact]
    // public async Task InMemory_EmailSearch_IsCaseSensitive()
    // {
        // await using var context = CreateContext();
        // context.Warriors.Add(NewWarrior("Ragnar"));   // ragnar@valhalla.se
        // await context.SaveChangesAsync();

        // var hit = await context.Warriors.FirstOrDefaultAsync(w => w.Email == "RAGNAR@VALHALLA.SE");

        // Assert.Null(hit);   // InMemory hittar den inte. SQL Server hade gjort det!
    // }
}
