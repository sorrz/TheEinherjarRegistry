using Microsoft.Extensions.DependencyInjection;
using WebPortal.Services;
using WebPortalIntegrationTests.Infra;

namespace WebPortalIntegrationTests.WarriorServiceIntegrationTests;

public class ServiceIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public ServiceIntegrationTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    private IServiceScope CreateScope() =>
        _factory.Services.CreateScope();

    [Fact]
    public async Task GetAllAsync_ReturnsEmptyList_WhenNoWarriors()
    {
        // Arrange
        using var scope = CreateScope();
        var warriorService = scope.ServiceProvider.GetRequiredService<IWarriorService>();

        // Act
        var result = await warriorService.GetAllAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }
}