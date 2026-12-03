using System.Net;
using Einherjar.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using WebPortal.Models;
using WebPortalIntegrationTests.Infra;

namespace WebPortalIntegrationTests;

// ============================================================================
// STEG 2.5 – HELA VÄGEN VIA HTTP (utan webbläsare)
// ----------------------------------------------------------------------------
// factory.CreateClient() ger en HttpClient som pratar med appen i minnet:
// routing -> Blazor-sidan -> handler -> service -> EF Core -> SQL Server.
// Blazor förrenderar sidan på servern, så listan finns redan i HTML-svaret.
//
// OBS: egen testklass = egen fixture = egen SQL Server-container.
// ============================================================================
public class WebPortalHttpTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public WebPortalHttpTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    // [Fact]
    // public async Task WarriorsPage_ShowsWarriorFromDatabase()
    // {
        // // Arrange: lägg en krigare direkt i databasen
        // var name = $"Lagertha-{Guid.NewGuid():N}"[..20];
        // using (var scope = _factory.Services.CreateScope())
        // {
            // var db = scope.ServiceProvider.GetRequiredService<WarriorDbContext>();
            // db.Warriors.Add(new Warrior { Name = name, Email = "lagertha@valhalla.se", PhoneNumber = "4" });
            // await db.SaveChangesAsync();
        // }

        // var client = _factory.CreateClient();

        // // Act
        // var response = await client.GetAsync("/warriors");
        // var html = await response.Content.ReadAsStringAsync();

        // // Assert
        // Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        // Assert.Contains("Warriors of Valhalla", html);
        // Assert.Contains(name, html);
    // }

    // [Fact]
    // public async Task UnknownPage_Returns404()
    // {
        // var client = _factory.CreateClient();

        // var response = await client.GetAsync("/finns-inte");

        // Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    // }
}
