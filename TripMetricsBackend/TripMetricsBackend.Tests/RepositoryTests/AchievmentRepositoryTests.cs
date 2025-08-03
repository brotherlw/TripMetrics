using Microsoft.EntityFrameworkCore;

using TripMetricsBackendFunctionApp.Models;
using TripMetricsBackendFunctionApp.Repositories;

namespace TripMetricsBackendFunctionApp.Tests.RepositoryTests;
public class AchievementRepositoryTests
{
    private DbContextOptions<AppDbContext> CreateNewContextOptions()
    {
        return new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
    }

    [Fact]
    public async Task AddAsync_AddsAchievement()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        var repo = new AchievementRepository(context);

        var achievement = new Achievement
        {
            Name = "Test",
            Description = "Desc",
            AchievementStartDate = DateOnly.FromDateTime(DateTime.Today),
            AchievementExpirationDate = DateOnly.FromDateTime(DateTime.Today.AddDays(1)),
            Category_Id = 1
        };
        await repo.AddAsync(achievement);

        Assert.Single(context.Achievements);
        Assert.Equal("Test", context.Achievements.Single().Name);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsAchievement_WhenExists()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        var achievement = new Achievement { Name = "Test", Description = "Desc", AchievementStartDate = DateOnly.FromDateTime(DateTime.UtcNow), AchievementExpirationDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1)), Category_Id = 1 };
        context.Achievements.Add(achievement);
        context.SaveChanges();
        var repo = new AchievementRepository(context);

        var result = await repo.GetByIdAsync(achievement.A_Id);

        Assert.NotNull(result);
        Assert.Equal("Test", result.Name);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNull_WhenNotExists()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        var repo = new AchievementRepository(context);

        var result = await repo.GetByIdAsync(999);

        Assert.Null(result);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllAchievements()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        context.Achievements.AddRange(
            new Achievement { Name = "A1", Description = "D1", AchievementStartDate = DateOnly.FromDateTime(DateTime.UtcNow), AchievementExpirationDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1)), Category_Id = 1 },
            new Achievement { Name = "A2", Description = "D2", AchievementStartDate = DateOnly.FromDateTime(DateTime.UtcNow), AchievementExpirationDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1)), Category_Id = 2 }
        );
        context.SaveChanges();
        var repo = new AchievementRepository(context);

        var achievements = (await repo.GetAllAsync()).ToList();

        Assert.Equal(2, achievements.Count);
    }

    [Fact]
    public async Task UpdateAsync_UpdatesAchievement()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        var achievement = new Achievement { Name = "A1", Description = "D1", AchievementStartDate = DateOnly.FromDateTime(DateTime.UtcNow), AchievementExpirationDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1)), Category_Id = 1 };
        context.Achievements.Add(achievement);
        context.SaveChanges();
        var repo = new AchievementRepository(context);

        achievement.Description = "Updated";
        await repo.UpdateAsync(achievement);

        var updated = await repo.GetByIdAsync(achievement.A_Id);
        Assert.Equal("Updated", updated.Description);
    }

    [Fact]
    public async Task DeleteAsync_RemovesAchievement_WhenExists()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        var achievement = new Achievement { Name = "A1", Description = "D1", AchievementStartDate = DateOnly.FromDateTime(DateTime.UtcNow), AchievementExpirationDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1)), Category_Id = 1 };
        context.Achievements.Add(achievement);
        context.SaveChanges();
        var repo = new AchievementRepository(context);

        await repo.DeleteAsync(achievement.A_Id);

        Assert.Empty(context.Achievements);
    }

    [Fact]
    public async Task DeleteAsync_DoesNothing_WhenNotExists()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        var repo = new AchievementRepository(context);

        await repo.DeleteAsync(999);

        Assert.Empty(context.Achievements);
    }

    [Fact]
    public async Task GetByCategoryIdAsync_ReturnsAchievementsForCategory()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        context.Achievements.AddRange(
            new Achievement { Name = "A1", Description = "D1", AchievementStartDate = DateOnly.FromDateTime(DateTime.UtcNow), AchievementExpirationDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1)), Category_Id = 1 },
            new Achievement { Name = "A2", Description = "D2", AchievementStartDate = DateOnly.FromDateTime(DateTime.UtcNow), AchievementExpirationDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1)), Category_Id = 2 }
        );
        context.SaveChanges();
        var repo = new AchievementRepository(context);

        var achievements = (await repo.GetByCategoryIdAsync(1)).ToList();

        Assert.Single(achievements);
        Assert.Equal("A1", achievements[0].Name);
    }

    [Fact]
    public async Task GetByNameAsync_ReturnsAchievement_WhenExists()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        context.Achievements.Add(new Achievement { Name = "A1", Description = "D1", AchievementStartDate = DateOnly.FromDateTime(DateTime.UtcNow), AchievementExpirationDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1)), Category_Id = 1 });
        context.SaveChanges();
        var repo = new AchievementRepository(context);

        var achievement = await repo.GetByNameAsync("A1");

        Assert.NotNull(achievement);
        Assert.Equal("A1", achievement.Name);
    }

    [Fact]
    public async Task GetByNameAsync_ReturnsNull_WhenNotExists()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        var repo = new AchievementRepository(context);

        var achievement = await repo.GetByNameAsync("NotFound");

        Assert.Null(achievement);
    }

    [Fact]
    public async Task SetCategoryToNullForAchievementsAsync_SetsCategoryIdToZero()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        context.Achievements.AddRange(
            new Achievement { Name = "A1", Description = "D1", AchievementStartDate = DateOnly.FromDateTime(DateTime.UtcNow), AchievementExpirationDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1)), Category_Id = 1 },
            new Achievement { Name = "A2", Description = "D2", AchievementStartDate = DateOnly.FromDateTime(DateTime.UtcNow), AchievementExpirationDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1)), Category_Id = 1 }
        );
        context.SaveChanges();
        var repo = new AchievementRepository(context);

        await repo.SetCategoryToNullForAchievementsAsync(1);

        var achievements = context.Achievements.Where(a => a.Category_Id == 0).ToList();
        Assert.Equal(2, achievements.Count);
    }

    [Fact]
    public async Task AddRangeAsync_AddsMultipleAchievements()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        var repo = new AchievementRepository(context);

        var achievements = new[]
        {
            new Achievement
            {
                Name = "Test1",
                Description = "Desc1",
                AchievementStartDate = DateOnly.FromDateTime(DateTime.Today),
                AchievementExpirationDate = DateOnly.FromDateTime(DateTime.Today.AddDays(1)),
                Category_Id = 1
            },
            new Achievement
            {
                Name = "Test2",
                Description = "Desc2",
                AchievementStartDate = DateOnly.FromDateTime(DateTime.Today),
                AchievementExpirationDate = DateOnly.FromDateTime(DateTime.Today.AddDays(2)),
                Category_Id = 2
            }
        };

        await repo.AddRangeAsync(achievements);

        Assert.Equal(2, context.Achievements.Count());
        Assert.Contains(context.Achievements, a => a.Name == "Test1");
        Assert.Contains(context.Achievements, a => a.Name == "Test2");
    }

    [Fact]
    public async Task SetCategoryToNullForAchievementsAsync_DoesNothing_WhenNoAchievementsMatch()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        context.Achievements.Add(new Achievement
        {
            Name = "A1",
            Description = "D1",
            AchievementStartDate = DateOnly.FromDateTime(DateTime.UtcNow),
            AchievementExpirationDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1)),
            Category_Id = 2
        });
        context.SaveChanges();
        var repo = new AchievementRepository(context);

        await repo.SetCategoryToNullForAchievementsAsync(1);

        Assert.All(context.Achievements, a => Assert.NotEqual(0, a.Category_Id));
    }
}