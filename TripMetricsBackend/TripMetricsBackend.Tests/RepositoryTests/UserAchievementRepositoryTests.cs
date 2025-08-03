using Microsoft.EntityFrameworkCore;

using TripMetricsBackendFunctionApp;
using TripMetricsBackendFunctionApp.Models;
using TripMetricsBackendFunctionApp.Repositories;

using Xunit;

namespace TripMetricsBackendFunctionApp.Tests.RepositoryTests;
public class UserAchievementRepositoryTests
{
    private DbContextOptions<AppDbContext> CreateNewContextOptions()
    {
        return new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
    }

    [Fact]
    public async Task AddAsync_AddsUserAchievement()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        var repo = new UserAchievementRepository(context);

        var ua = new UserAchievement { U_Id = "u1", A_Id = 1, AchievementPercentage = 50 };
        await repo.AddAsync(ua);

        Assert.Single(context.UserAchievements);
        Assert.Equal("u1", context.UserAchievements.Single().U_Id);
        Assert.Equal(1, context.UserAchievements.Single().A_Id);
    }

    [Fact]
    public async Task AddRangeAsync_AddsMultipleUserAchievements()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        var repo = new UserAchievementRepository(context);

        var uas = new[]
        {
            new UserAchievement { U_Id = "u1", A_Id = 1, AchievementPercentage = 10 },
            new UserAchievement { U_Id = "u2", A_Id = 2, AchievementPercentage = 20 }
        };
        await repo.AddRangeAsync(uas);

        Assert.Equal(2, context.UserAchievements.Count());
    }

    [Fact]
    public async Task GetByIdsAsync_ReturnsUserAchievement_WhenExists()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        var ua = new UserAchievement { U_Id = "u1", A_Id = 1, AchievementPercentage = 50 };
        context.UserAchievements.Add(ua);
        context.SaveChanges();
        var repo = new UserAchievementRepository(context);

        var result = await repo.GetByIdsAsync("u1", 1);

        Assert.NotNull(result);
        Assert.Equal("u1", result.U_Id);
        Assert.Equal(1, result.A_Id);
    }

    [Fact]
    public async Task GetByIdsAsync_ReturnsNull_WhenNotExists()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        var repo = new UserAchievementRepository(context);

        var result = await repo.GetByIdsAsync("u1", 1);

        Assert.Null(result);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllUserAchievements()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        context.UserAchievements.AddRange(
            new UserAchievement { U_Id = "u1", A_Id = 1, AchievementPercentage = 10 },
            new UserAchievement { U_Id = "u2", A_Id = 2, AchievementPercentage = 20 }
        );
        context.SaveChanges();
        var repo = new UserAchievementRepository(context);

        var uas = (await repo.GetAllAsync()).ToList();

        Assert.Equal(2, uas.Count);
    }

    [Fact]
    public async Task GetByUserIdAsync_ReturnsUserAchievementsWithNavigation()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        var category = new Category { C_Id = 1, Description = "Cat" };
        var achievement = new Achievement
        {
            A_Id = 1,
            Name = "Ach",
            Description = "Desc",
            AchievementStartDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-1)),
            AchievementExpirationDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1)),
            Category_Id = 1,
            Category = category
        };
        context.Categories.Add(category);
        context.Achievements.Add(achievement);
        context.UserAchievements.Add(new UserAchievement { U_Id = "u1", A_Id = 1, Achievement = achievement });
        context.SaveChanges();

        var repo = new UserAchievementRepository(context);

        var result = (await repo.GetByUserIdAsync("u1")).ToList();

        Assert.Single(result);
        Assert.NotNull(result[0].Achievement);
        Assert.NotNull(result[0].Achievement.Category);
        Assert.Equal("Cat", result[0].Achievement.Category.Description);
    }

    [Fact]
    public async Task UpdateAsync_UpdatesUserAchievement()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        var ua = new UserAchievement { U_Id = "u1", A_Id = 1, AchievementPercentage = 10 };
        context.UserAchievements.Add(ua);
        context.SaveChanges();
        var repo = new UserAchievementRepository(context);

        ua.AchievementPercentage = 99;
        await repo.UpdateAsync(ua);

        var updated = await repo.GetByIdsAsync("u1", 1);
        Assert.Equal(99, updated.AchievementPercentage);
    }

    [Fact]
    public async Task DeleteAsync_RemovesUserAchievement_WhenExists()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        var ua = new UserAchievement { U_Id = "u1", A_Id = 1, AchievementPercentage = 10 };
        context.UserAchievements.Add(ua);
        context.SaveChanges();
        var repo = new UserAchievementRepository(context);

        await repo.DeleteAsync("u1", 1);

        Assert.Empty(context.UserAchievements);
    }

    [Fact]
    public async Task DeleteAsync_DoesNothing_WhenNotExists()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        var repo = new UserAchievementRepository(context);

        await repo.DeleteAsync("u1", 1);

        Assert.Empty(context.UserAchievements);
    }

    [Fact]
    public async Task CheckAndCreateAllUserAchievementsAsync_CreatesMissingUserAchievements()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);

        var user1 = new User { U_Id = "u1", Name = "User1" };
        var user2 = new User { U_Id = "u2", Name = "User2" };
        var achievement = new Achievement
        {
            A_Id = 1,
            Name = "Ach",
            Description = "Desc",
            AchievementStartDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-1)),
            AchievementExpirationDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1))
        };
        context.Users.AddRange(user1, user2);
        context.Achievements.Add(achievement);
        context.SaveChanges();

        var repo = new UserAchievementRepository(context);

        var created = await repo.CheckAndCreateAllUserAchievementsAsync();

        Assert.Equal(2, created);
        Assert.Equal(2, context.UserAchievements.Count());
    }

    [Fact]
    public async Task CheckAndCreateUserAchievementsAsync_CreatesForSingleUser()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);

        var user = new User { U_Id = "u1", Name = "User1" };
        var achievement = new Achievement
        {
            A_Id = 1,
            Name = "Ach",
            Description = "Desc",
            AchievementStartDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-1)),
            AchievementExpirationDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1))
        };
        context.Users.Add(user);
        context.Achievements.Add(achievement);
        context.SaveChanges();

        var repo = new UserAchievementRepository(context);

        var created = await repo.CheckAndCreateUserAchievementsAsync("u1");

        Assert.Equal(1, created);
        Assert.Single(context.UserAchievements);
    }

    [Fact]
    public async Task CheckAndCreateUserAchievementsAsync_ReturnsZeroForNonExistentUser()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);

        var achievement = new Achievement
        {
            A_Id = 1,
            Name = "Ach",
            Description = "Desc",
            AchievementStartDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-1)),
            AchievementExpirationDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1))
        };
        context.Achievements.Add(achievement);
        context.SaveChanges();

        var repo = new UserAchievementRepository(context);

        var created = await repo.CheckAndCreateUserAchievementsAsync("no_user");

        Assert.Equal(0, created);
        Assert.Empty(context.UserAchievements);
    }

    [Fact]
    public async Task LockExpiredUserAchievementsAsync_LocksExpiredAchievements()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);

        var achievement = new Achievement
        {
            A_Id = 1,
            Name = "Expired",
            Description = "Desc",
            AchievementStartDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-10)),
            AchievementExpirationDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-5))
        };
        context.Achievements.Add(achievement);
        context.UserAchievements.Add(new UserAchievement { U_Id = "u1", A_Id = 1, Achievement = achievement, IsLocked = false });
        context.SaveChanges();

        var repo = new UserAchievementRepository(context);

        await repo.LockExpiredUserAchievementsAsync();

        var ua = context.UserAchievements.First();
        Assert.True(ua.IsLocked);
    }

    [Fact]
    public async Task UpdateUserAchievementsProgressAsync_UpdatesTripCountProgress()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);

        // Arrange: Achievement requires 2 trips, active now
        var achievement = new Achievement
        {
            A_Id = 1,
            Name = "Trip Count",
            Description = "Test description",
            AchievementStartDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-1)),
            AchievementExpirationDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1)),
            RequiredTripCount = 2
        };
        context.Achievements.Add(achievement);
        context.UserAchievements.Add(new UserAchievement { U_Id = "u1", A_Id = 1, Achievement = achievement });
        context.DriverLogbooks.Add(new DriverLogbook { U_Id = "u1", Start_Date_Time = DateTime.UtcNow, End_Date_Time = DateTime.UtcNow.AddMinutes(10), DistanceKm = 10, TopSpeedKmH = 50 });
        context.DriverLogbooks.Add(new DriverLogbook { U_Id = "u1", Start_Date_Time = DateTime.UtcNow.AddHours(1), End_Date_Time = DateTime.UtcNow.AddHours(1).AddMinutes(10), DistanceKm = 10, TopSpeedKmH = 50 });
        context.SaveChanges();

        var repo = new UserAchievementRepository(context);

        // Act
        await repo.UpdateUserAchievementsProgressAsync("u1");

        // Assert
        var ua = context.UserAchievements.First();
        Assert.Equal(100, ua.AchievementPercentage);
    }

    [Fact]
    public async Task UpdateUserAchievementsProgressAsync_UpdatesDistanceProgress()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);

        // Arrange: Achievement requires 100km, active now
        var achievement = new Achievement
        {
            A_Id = 2,
            Name = "Distance",
            Description = "Test description",
            AchievementStartDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-1)),
            AchievementExpirationDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1)),
            RequiredDistanceKm = 100
        };
        context.Achievements.Add(achievement);
        context.UserAchievements.Add(new UserAchievement { U_Id = "u2", A_Id = 2, Achievement = achievement });
        context.DriverLogbooks.Add(new DriverLogbook { U_Id = "u2", Start_Date_Time = DateTime.UtcNow, End_Date_Time = DateTime.UtcNow.AddMinutes(10), DistanceKm = 40, TopSpeedKmH = 50 });
        context.DriverLogbooks.Add(new DriverLogbook { U_Id = "u2", Start_Date_Time = DateTime.UtcNow.AddHours(1), End_Date_Time = DateTime.UtcNow.AddHours(1).AddMinutes(10), DistanceKm = 60, TopSpeedKmH = 50 });
        context.SaveChanges();

        var repo = new UserAchievementRepository(context);

        // Act
        await repo.UpdateUserAchievementsProgressAsync("u2");

        // Assert
        var ua = context.UserAchievements.First();
        Assert.Equal(100, ua.AchievementPercentage);
    }

    [Fact]
    public async Task UpdateUserAchievementsProgressAsync_DoesNotUpdateInactiveAchievement()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);

        // Arrange: Achievement not active now
        var achievement = new Achievement
        {
            A_Id = 4,
            Name = "Inactive",
            Description = "Test description",
            AchievementStartDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-10)),
            AchievementExpirationDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-5)),
            RequiredTripCount = 1
        };
        context.Achievements.Add(achievement);
        context.UserAchievements.Add(new UserAchievement { U_Id = "u4", A_Id = 4, Achievement = achievement, AchievementPercentage = 42 });
        context.DriverLogbooks.Add(new DriverLogbook { U_Id = "u4", Start_Date_Time = DateTime.UtcNow, End_Date_Time = DateTime.UtcNow.AddMinutes(10), DistanceKm = 10, TopSpeedKmH = 50 });
        context.SaveChanges();

        var repo = new UserAchievementRepository(context);

        // Act
        await repo.UpdateUserAchievementsProgressAsync("u4");

        // Assert
        var ua = context.UserAchievements.First();
        Assert.Equal(42, ua.AchievementPercentage); // Should not change
    }

    [Fact]
    public async Task UpdateUserAchievementsProgressAsync_ZeroProgressIfNoLogbooks()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);

        // Arrange: Achievement requires 2 trips, active now, but no logbooks
        var achievement = new Achievement
        {
            A_Id = 5,
            Name = "No Trips",
            Description = "Test description",
            AchievementStartDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-1)),
            AchievementExpirationDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1)),
            RequiredTripCount = 2
        };
        context.Achievements.Add(achievement);
        context.UserAchievements.Add(new UserAchievement { U_Id = "u5", A_Id = 5, Achievement = achievement });
        context.SaveChanges();

        var repo = new UserAchievementRepository(context);

        // Act
        await repo.UpdateUserAchievementsProgressAsync("u5");

        // Assert
        var ua = context.UserAchievements.First();
        Assert.Equal(0, ua.AchievementPercentage);
    }
}