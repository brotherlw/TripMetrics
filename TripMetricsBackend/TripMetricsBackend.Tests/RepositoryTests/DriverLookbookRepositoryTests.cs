using Microsoft.EntityFrameworkCore;
using TripMetricsBackendFunctionApp.Models;
using TripMetricsBackendFunctionApp.Repositories;
using Xunit;

namespace TripMetricsBackendFunctionApp.Tests.RepositoryTests;

public class DriverLogbookRepositoryTests
{
    private DbContextOptions<AppDbContext> CreateNewContextOptions()
    {
        return new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
    }

    [Fact]
    public async Task AddAsync_AddsLogbook()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);

        var repo = new DriverLogbookRepository(context);

        var logbook = new DriverLogbook
        {
            U_Id = "u1",
            Start_Date_Time = DateTime.UtcNow,
            End_Date_Time = DateTime.UtcNow.AddHours(2),
            DistanceKm = 100,
            TopSpeedKmH = 120
        };
        await repo.AddAsync(logbook);

        Assert.Single(context.DriverLogbooks);
        Assert.Equal("u1", context.DriverLogbooks.Single().U_Id);
    }

    [Fact]
    public async Task AddAsync_AddsLogbookWithGPSPositions()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);

        var repo = new DriverLogbookRepository(context);

        var logbook = new DriverLogbook
        {
            U_Id = "u2",
            Start_Date_Time = DateTime.UtcNow,
            End_Date_Time = DateTime.UtcNow.AddHours(1),
            DistanceKm = 50,
            TopSpeedKmH = 90,
            GPSPositions = new[]
            {
                new GPSPosition { Date_Time = DateTime.UtcNow, GPS_Coordinates = "1,2" }
            }
        };
        await repo.AddAsync(logbook);

        var saved = context.DriverLogbooks.Include(l => l.GPSPositions).Single();
        Assert.Single(saved.GPSPositions);
        Assert.Equal("1,2", saved.GPSPositions.First().GPS_Coordinates);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsLogbookWithGPS_WhenExists()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        var logbook = new DriverLogbook
        {
            U_Id = "u1",
            Start_Date_Time = DateTime.UtcNow,
            End_Date_Time = DateTime.UtcNow.AddHours(2),
            DistanceKm = 100,
            TopSpeedKmH = 120,
            GPSPositions = new[]
            {
                new GPSPosition { Date_Time = DateTime.UtcNow, GPS_Coordinates = "1,2" }
            }
        };
        context.DriverLogbooks.Add(logbook);
        context.SaveChanges();

        var repo = new DriverLogbookRepository(context);

        var result = await repo.GetByIdAsync(logbook.DL_Id);

        Assert.NotNull(result);
        Assert.Equal("u1", result.U_Id);
        Assert.Single(result.GPSPositions);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNull_WhenNotExists()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);

        var repo = new DriverLogbookRepository(context);

        var result = await repo.GetByIdAsync(999);

        Assert.Null(result);
    }

    [Fact]
    public async Task GetByUserIdAsync_ReturnsLogbooksForUser()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        context.DriverLogbooks.AddRange(
            new DriverLogbook { U_Id = "u1", Start_Date_Time = DateTime.UtcNow, End_Date_Time = DateTime.UtcNow.AddMinutes(30), DistanceKm = 10, TopSpeedKmH = 80 },
            new DriverLogbook { U_Id = "u2", Start_Date_Time = DateTime.UtcNow, End_Date_Time = DateTime.UtcNow.AddMinutes(60), DistanceKm = 20, TopSpeedKmH = 90 }
        );
        context.SaveChanges();

        var repo = new DriverLogbookRepository(context);

        var logbooks = (await repo.GetByUserIdAsync("u1")).ToList();

        Assert.Single(logbooks);
        Assert.Equal("u1", logbooks[0].U_Id);
    }

    [Fact]
    public async Task GetByUserIdAsync_ReturnsEmpty_WhenUserHasNoLogbooks()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);

        var repo = new DriverLogbookRepository(context);

        var logbooks = (await repo.GetByUserIdAsync("nouser")).ToList();

        Assert.Empty(logbooks);
    }

    [Fact]
    public async Task UpdateAsync_UpdatesLogbook()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        var logbook = new DriverLogbook { U_Id = "u1", Start_Date_Time = DateTime.UtcNow, End_Date_Time = DateTime.UtcNow.AddMinutes(30), DistanceKm = 10, TopSpeedKmH = 80 };
        context.DriverLogbooks.Add(logbook);
        context.SaveChanges();

        var repo = new DriverLogbookRepository(context);

        logbook.DistanceKm = 99;
        await repo.UpdateAsync(logbook);

        var updated = await repo.GetByIdAsync(logbook.DL_Id);
        Assert.Equal(99, updated.DistanceKm);
    }

    [Fact]
    public async Task DeleteAsync_RemovesLogbook_WhenExists()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        var logbook = new DriverLogbook { U_Id = "u1", Start_Date_Time = DateTime.UtcNow, End_Date_Time = DateTime.UtcNow.AddMinutes(30), DistanceKm = 10, TopSpeedKmH = 80 };
        context.DriverLogbooks.Add(logbook);
        context.SaveChanges();

        var repo = new DriverLogbookRepository(context);

        await repo.DeleteAsync(logbook.DL_Id);

        Assert.Empty(context.DriverLogbooks);
    }

    [Fact]
    public async Task DeleteAsync_DoesNothing_WhenNotExists()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);

        var repo = new DriverLogbookRepository(context);

        await repo.DeleteAsync(999);

        Assert.Empty(context.DriverLogbooks);
    }
}