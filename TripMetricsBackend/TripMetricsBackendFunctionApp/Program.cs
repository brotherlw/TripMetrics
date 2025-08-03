using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

using TripMetricsBackendFunctionApp;
using TripMetricsBackendFunctionApp.Interfaces;
using TripMetricsBackendFunctionApp.Repositories;

var builder = FunctionsApplication.CreateBuilder(args);

var configuration = builder.Configuration;

// Use GetConnectionString for Azure compatibility
var sqlConnectionString = configuration.GetConnectionString("SqlConnectionString")
    ?? throw new InvalidOperationException("SqlConnectionString not configured.");

// Register AppDbContext for DI
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(sqlConnectionString));

// Register repositories for DI
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IFriendshipRepository, FriendshipRepository>();
builder.Services.AddScoped<IAchievementRepository, AchievementRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<IUserAchievementRepository, UserAchievementRepository>();
builder.Services.AddScoped<IDriverLogbookRepository, DriverLogbookRepository>();
builder.Services.AddScoped<IGPSPositionRepository, GPSPositionRepository>();
builder.Services.AddScoped<IRecurringAchievementRepository, RecurringAchievementRepository>();
builder.Services.AddScoped<IDriverStatisticsRepository, DriverStatisticsRepository>();
builder.Services.AddScoped<IFriendshipRequestRepository, FriendshipRequestRepository>();

builder.Services.AddLogging();

var host = builder.Build();

// Optional: Auto-migrate DB in local environment
var env = Environment.GetEnvironmentVariable("AZURE_FUNCTIONS_ENVIRONMENT");
if (env == "Local")
{
    using var scope = host.Services.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    dbContext.Database.Migrate();
}

host.Run();

//$env:SqlConnectionString= "Server=tcp:tripmetricsdbserver.database.windows.net,1433;Initial Catalog=TripMetricsDb;Persist Security Info=False;User ID=TripMetrics;Password=Niklas1!;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;"
//dotnet ef migrations add <name>
//dotnet ef database update