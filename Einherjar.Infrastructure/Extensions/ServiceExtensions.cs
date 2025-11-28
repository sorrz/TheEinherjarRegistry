using Einherjar.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Einherjar.Infrastructure.Extensions;

public static class ServiceExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("WarriorDb");

        // Register DbContext
        services.AddDbContext<WarriorDbContext>(options =>
            options.UseSqlServer(connectionString));

        return services;
    }
}