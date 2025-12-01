using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.DependencyInjection;
using WebPortal.Handlers;
using WebPortal.Models;
using WebPortal.Services;
using WebPortalIntegrationTests.Infra;

namespace WebPortalIntegrationTests.WarriorServiceIntegrationTests;

public class ServiceIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;
    private WarriorHandler _sut;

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
        _sut = new WarriorHandler(warriorService);
        var result = await _sut.GetWarriorsAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Fact]
    public async Task CreateWarriorAsync_ReturnsWarrior_WhenValidWarrior()
    {
        // Arrange
        using var scope = CreateScope();
        var warriorService = scope.ServiceProvider.GetRequiredService<IWarriorService>();
        _sut = new WarriorHandler(warriorService);
        
        // Act
        var name = "Test Warrior";
        var email = "";
        var phoneNumber = "0123456789";
        var newWarrior = new Warrior { Name = name, Email = email, PhoneNumber = phoneNumber };

        
        var createdWarrior = await _sut.CreateWarriorAsync(newWarrior);

        // Assert
        Assert.NotNull(createdWarrior);
    }
}