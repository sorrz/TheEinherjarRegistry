using Einherjar.Infrastructure.Data;
using Einherjar.Infrastructure.Extensions;
using WebPortal.Components;
using WebPortal.Handlers;
using WebPortal.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// // Database Configuration
// var connectionString = builder.Configuration.GetConnectionString("WarriorDb");

// Application + Infrastructure
builder.Services.AddInfrastructure(builder.Configuration);


// Register service implementations
builder.Services.AddScoped<IWarriorService, WarriorService>();
builder.Services.AddScoped<IWarriorHandler, WarriorHandler>();

var app = builder.Build();
// Only seed if not in testing environment
if (app.Environment.EnvironmentName != "Testing")
{
    using (var scope = app.Services.CreateScope())
    {
        var db = scope.ServiceProvider.GetRequiredService<WarriorDbContext>();
        SeedDatabase.DoSeed(db);
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();

// NEEDED FOR INTEGRATION TESTING
public partial class Program()
{
    
}