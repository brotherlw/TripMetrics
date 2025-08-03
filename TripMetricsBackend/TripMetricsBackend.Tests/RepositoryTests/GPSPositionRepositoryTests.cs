using Microsoft.EntityFrameworkCore;

using TripMetricsBackendFunctionApp.Models;
using TripMetricsBackendFunctionApp.Repositories;

using Xunit;

namespace TripMetricsBackendFunctionApp.Tests.RepositoryTests;
public class GPSPositionRepositoryTests
{
    private DbContextOptions<AppDbContext> CreateNewContextOptions()
    {
        return new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
    }

    [Fact]
    public async Task AddAsync_AddsGPSPosition()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        var repo = new GPSPositionRepository(context);

        var gps = new GPSPosition { DL_Id = 1, Date_Time = DateTime.UtcNow, GPS_Coordinates = "1,2" };
        await repo.AddAsync(gps);

        Assert.Single(context.GPSPositions);
        Assert.Equal("1,2", context.GPSPositions.Single().GPS_Coordinates);
    }


    [Fact]
    public async Task AddAsync_DoesNotAddDuplicateWithSameTimestamp()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        var repo = new GPSPositionRepository(context);

        var timestamp = DateTime.UtcNow;
        var gps1 = new GPSPosition { DL_Id = 1, Date_Time = timestamp, GPS_Coordinates = "1,2" };
        var gps2 = new GPSPosition { DL_Id = 1, Date_Time = timestamp, GPS_Coordinates = "1,2" };
        await repo.AddAsync(gps1);
        await repo.AddAsync(gps2);

        Assert.Single(context.GPSPositions);
    }

    [Fact]
    public async Task AddAsync_AllowsDuplicateWithDifferentTimestamp()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        var repo = new GPSPositionRepository(context);

        var gps1 = new GPSPosition { DL_Id = 1, Date_Time = DateTime.UtcNow, GPS_Coordinates = "1,2" };
        var gps2 = new GPSPosition { DL_Id = 1, Date_Time = gps1.Date_Time.AddSeconds(1), GPS_Coordinates = "1,2" };
        await repo.AddAsync(gps1);
        await repo.AddAsync(gps2);

        Assert.Equal(2, context.GPSPositions.Count());
    }

    [Fact]
    public async Task AddRangeAsync_AddsMultipleGPSPositions()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        var repo = new GPSPositionRepository(context);

        var gpsList = new[]
        {
            new GPSPosition { DL_Id = 1, Date_Time = DateTime.UtcNow, GPS_Coordinates = "1,2" },
            new GPSPosition { DL_Id = 2, Date_Time = DateTime.UtcNow, GPS_Coordinates = "3,4" }
        };
        await repo.AddRangeAsync(gpsList);

        Assert.Equal(2, context.GPSPositions.Count());
    }

    [Fact]
    public async Task AddRangeAsync_DoesNothing_WhenEmpty()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        var repo = new GPSPositionRepository(context);

        await repo.AddRangeAsync(Array.Empty<GPSPosition>());

        Assert.Empty(context.GPSPositions);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsGPSPosition_WhenExists()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        var gps = new GPSPosition { DL_Id = 1, Date_Time = DateTime.UtcNow, GPS_Coordinates = "1,2" };
        context.GPSPositions.Add(gps);
        context.SaveChanges();
        var repo = new GPSPositionRepository(context);

        var result = await repo.GetByIdAsync(gps.G_Id);

        Assert.NotNull(result);
        Assert.Equal("1,2", result.GPS_Coordinates);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNull_WhenNotExists()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        var repo = new GPSPositionRepository(context);

        var result = await repo.GetByIdAsync(999);

        Assert.Null(result);
    }

    [Fact]
    public async Task GetByLogbookIdAsync_ReturnsPositionsForLogbook()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        context.GPSPositions.AddRange(
            new GPSPosition { DL_Id = 1, Date_Time = DateTime.UtcNow, GPS_Coordinates = "1,2" },
            new GPSPosition { DL_Id = 2, Date_Time = DateTime.UtcNow, GPS_Coordinates = "3,4" }
        );
        context.SaveChanges();
        var repo = new GPSPositionRepository(context);

        var positions = (await repo.GetByLogbookIdAsync(1)).ToList();

        Assert.Single(positions);
        Assert.Equal("1,2", positions[0].GPS_Coordinates);
    }

    [Fact]
    public async Task UpdateAsync_UpdatesGPSPosition()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        var gps = new GPSPosition { DL_Id = 1, Date_Time = DateTime.UtcNow, GPS_Coordinates = "1,2" };
        context.GPSPositions.Add(gps);
        context.SaveChanges();
        var repo = new GPSPositionRepository(context);

        gps.GPS_Coordinates = "9,9";
        await repo.UpdateAsync(gps);

        var updated = await repo.GetByIdAsync(gps.G_Id);
        Assert.Equal("9,9", updated.GPS_Coordinates);
    }

    [Fact]
    public async Task DeleteAsync_RemovesGPSPosition_WhenExists()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        var gps = new GPSPosition { DL_Id = 1, Date_Time = DateTime.UtcNow, GPS_Coordinates = "1,2" };
        context.GPSPositions.Add(gps);
        context.SaveChanges();
        var repo = new GPSPositionRepository(context);

        await repo.DeleteAsync(gps.G_Id);

        Assert.Empty(context.GPSPositions);
    }

    [Fact]
    public async Task DeleteAsync_DoesNothing_WhenNotExists()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        var repo = new GPSPositionRepository(context);

        await repo.DeleteAsync(999);

        Assert.Empty(context.GPSPositions);
    }
}