
//using Microsoft.OpenApi.Models;
using FleetDashApi.Configuration;
using FleetDashApi.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Builder;

// ================================================================
// 1. LOAD CONFIGURATION
// ================================================================
// ConfigurationLoader.Load() reads appsettings.json and environment
// variables, binds them to AppSettings, and returns the object.
// 
// At this point, we know which environment we're in and how to
// connect to the database.
var settings = ConfigurationLoader.Load();

// ================================================================
// 2. BUILD THE APPLICATION
// ================================================================
var builder = WebApplication.CreateBuilder(args);

// ================================================================
// 3. CONFIGURE DATABASE (SQLite)
// ================================================================
// AddDbContext registers our FleetDbContext with the DI container.
// We tell it to use SQLite with the connection string from settings.
// 
// "options.UseSqlite()" means: use SQLite as the database provider.
// The connection string tells it which file to use (fleet.db).
builder.Services.AddDbContext<FleetDbContext>(options =>
    options.UseSqlite(settings.Database.ConnectionString));

// ================================================================
// 4. CONFIGURE API SERVICES
// ================================================================
// AddControllers adds all our API controllers (like FleetController)
builder.Services.AddControllers();

// Add Swagger - automatically generates API documentation
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ================================================================
// 5. CONFIGURE CORS (Cross-Origin Resource Sharing)
// ================================================================
// CORS allows the HTML dashboard (running on a different port) to
// call this API. Without CORS, the browser would block requests.
// 
// "AllowAnyOrigin" means any website can call this API.
// In production, you'd restrict this to specific domains.
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        });
});

// ================================================================
// 6. BUILD THE APP
// ================================================================
var app = builder.Build();

// ================================================================
// 7. CONFIGURE THE HTTP PIPELINE
// ================================================================
    
app.UseSwagger();
app.UseSwaggerUI();


// Redirect HTTP to HTTPS (security best practice)
//app.UseHttpsRedirection();

// Enable CORS (must be before authorization)
app.UseCors("AllowAll");

// Enable authorization (we don't have any yet, but this is where it goes)
app.UseAuthorization();

// Map controllers (connect URLs to controller actions)
app.MapControllers();

// ================================================================
// 8. SHOW CONFIGURATION ON STARTUP
// ================================================================
Console.WriteLine($"🚀 FleetDash API Starting...");
Console.WriteLine($"📁 Environment: {settings.Environment}");
Console.WriteLine($"🗄️  Database: {settings.Database.Provider}");
Console.WriteLine($"📝 Log Level: {settings.Logging.Level}");

// ================================================================
// 9. CREATE AND SEED THE DATABASE
// ================================================================
// EnsureCreated() checks if the database exists.
// If not, it creates it and runs the seeding code from OnModelCreating.
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<FleetDbContext>();
    dbContext.Database.EnsureCreated(); // Creates database + tables + seeds data
    Console.WriteLine($"✅ Database initialized with {dbContext.FleetVehicles.Count()} vehicles");
}

// ================================================================
// 10. RUN THE APPLICATION
// ================================================================
app.Run();