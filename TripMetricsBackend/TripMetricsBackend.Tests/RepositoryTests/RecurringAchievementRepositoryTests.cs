using Microsoft.EntityFrameworkCore;
using TripMetricsBackendFunctionApp.Models;
using TripMetricsBackendFunctionApp.Repositories;
using Xunit;
using System.Linq;

namespace TripMetricsBackendFunctionApp.Tests.RepositoryTests;

public class RecurringAchievementRepositoryTests
{
    private DbContextOptions<AppDbContext> CreateNewContextOptions()
    {
        return new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
    }

    private Achievement CreateAchievement(int id = 1)
    {
        return new Achievement
        {
            A_Id = id,
            Name = $"Ach{id}",
            Description = $"Desc{id}",
            AchievementStartDate = DateOnly.FromDateTime(DateTime.UtcNow),
            AchievementExpirationDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(10)),
            Category_Id = 1
        };
    }

    private Category CreateCategory(int id = 1)
    {
        return new Category
        {
            C_Id = id,
            Description = $"Cat{id}"
        };
    }

    [Fact]
    public async Task AddAsync_AddsRecurringAchievement()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        var category = CreateCategory();
        context.Categories.Add(category);

        var achievement = CreateAchievement();
        achievement.Category = category;
        context.Achievements.Add(achievement);
        context.SaveChanges();

        var repo = new RecurringAchievementRepository(context);

        var recurring = new RecurringAchievement
        {
            Achievement_Id = achievement.A_Id,
            StartDate = DateOnly.FromDateTime(DateTime.UtcNow),
            EndDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(30)),
            Recurrence = RecurrenceType.Daily,
            NextOccurrence = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1))
        };

        await repo.AddAsync(recurring);

        Assert.Single(context.RecurringAchievements);
        Assert.Equal(achievement.A_Id, context.RecurringAchievements.Single().Achievement_Id);
    }

    [Fact]
    public async Task AddRangeAsync_AddsMultipleRecurringAchievements()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        var category = CreateCategory();
        context.Categories.Add(category);

        var achievement = CreateAchievement();
        achievement.Category = category;
        context.Achievements.Add(achievement);
        context.SaveChanges();

        var repo = new RecurringAchievementRepository(context);

        var recs = new[]
        {
            new RecurringAchievement
            {
                Achievement_Id = achievement.A_Id,
                StartDate = DateOnly.FromDateTime(DateTime.UtcNow),
                EndDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(10)),
                Recurrence = RecurrenceType.Weekly,
                NextOccurrence = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(7))
            },
            new RecurringAchievement
            {
                Achievement_Id = achievement.A_Id,
                StartDate = DateOnly.FromDateTime(DateTime.UtcNow),
                EndDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(20)),
                Recurrence = RecurrenceType.Monthly,
                NextOccurrence = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(30))
            }
        };

        await repo.AddRangeAsync(recs);

        Assert.Equal(2, context.RecurringAchievements.Count());
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsRecurringAchievementWithNavigation_WhenExists()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        var category = CreateCategory();
        context.Categories.Add(category);

        var achievement = CreateAchievement();
        achievement.Category = category;
        context.Achievements.Add(achievement);
        context.SaveChanges();

        var recurring = new RecurringAchievement
        {
            Achievement_Id = achievement.A_Id,
            Achievement = achievement,
            StartDate = DateOnly.FromDateTime(DateTime.UtcNow),
            EndDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(10)),
            Recurrence = RecurrenceType.Daily,
            NextOccurrence = DateOnly.FromDateTime(DateTime.UtcNow)
        };
        context.RecurringAchievements.Add(recurring);
        context.SaveChanges();

        var repo = new RecurringAchievementRepository(context);

        var result = await repo.GetByIdAsync(recurring.RA_Id);

        Assert.NotNull(result);
        Assert.NotNull(result.Achievement);
        Assert.NotNull(result.Achievement.Category);
        Assert.Equal(category.Description, result.Achievement.Category.Description);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNull_WhenNotExists()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        var repo = new RecurringAchievementRepository(context);

        var result = await repo.GetByIdAsync(999);

        Assert.Null(result);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllRecurringAchievementsWithNavigation()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        var category = CreateCategory();
        context.Categories.Add(category);

        var achievement = CreateAchievement();
        achievement.Category = category;
        context.Achievements.Add(achievement);
        context.SaveChanges();

        context.RecurringAchievements.AddRange(
            new RecurringAchievement
            {
                Achievement_Id = achievement.A_Id,
                Achievement = achievement,
                StartDate = DateOnly.FromDateTime(DateTime.UtcNow),
                EndDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(10)),
                Recurrence = RecurrenceType.Daily,
                NextOccurrence = DateOnly.FromDateTime(DateTime.UtcNow)
            },
            new RecurringAchievement
            {
                Achievement_Id = achievement.A_Id,
                Achievement = achievement,
                StartDate = DateOnly.FromDateTime(DateTime.UtcNow),
                EndDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(20)),
                Recurrence = RecurrenceType.Weekly,
                NextOccurrence = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(7))
            }
        );
        context.SaveChanges();

        var repo = new RecurringAchievementRepository(context);

        var all = (await repo.GetAllAsync()).ToList();

        Assert.Equal(2, all.Count);
        Assert.All(all, r => Assert.NotNull(r.Achievement));
        Assert.All(all, r => Assert.NotNull(r.Achievement.Category));
    }

    [Fact]
    public async Task DeleteAsync_RemovesRecurringAchievement_WhenExists()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        var category = CreateCategory();
        context.Categories.Add(category);

        var achievement = CreateAchievement();
        achievement.Category = category;
        context.Achievements.Add(achievement);
        context.SaveChanges();

        var recurring = new RecurringAchievement
        {
            Achievement_Id = achievement.A_Id,
            StartDate = DateOnly.FromDateTime(DateTime.UtcNow),
            EndDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(10)),
            Recurrence = RecurrenceType.Daily,
            NextOccurrence = DateOnly.FromDateTime(DateTime.UtcNow)
        };
        context.RecurringAchievements.Add(recurring);
        context.SaveChanges();

        var repo = new RecurringAchievementRepository(context);

        await repo.DeleteAsync(recurring.RA_Id);

        Assert.Empty(context.RecurringAchievements);
    }

    [Fact]
    public async Task DeleteAsync_DoesNothing_WhenNotExists()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        var repo = new RecurringAchievementRepository(context);

        await repo.DeleteAsync(999);

        Assert.Empty(context.RecurringAchievements);
    }

    [Fact]
    public async Task GetDueAsync_ReturnsOnlyDueRecurringAchievements()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        var category = CreateCategory();
        context.Categories.Add(category);

        var achievement = CreateAchievement();
        achievement.Category = category;
        context.Achievements.Add(achievement);
        context.SaveChanges();

        // Use a fixed date for both test and repository
        var fixedDate = new DateOnly(2024, 6, 1); // Example date

        var due = new RecurringAchievement
        {
            Achievement_Id = achievement.A_Id,
            Achievement = achievement, // Set navigation property
            StartDate = fixedDate.AddDays(-1),
            EndDate = fixedDate.AddDays(1),
            Recurrence = RecurrenceType.Daily,
            NextOccurrence = fixedDate
        };
        var notDue = new RecurringAchievement
        {
            Achievement_Id = achievement.A_Id,
            Achievement = achievement, // Set navigation property
            StartDate = fixedDate.AddDays(-10),
            EndDate = fixedDate.AddDays(-5),
            Recurrence = RecurrenceType.Daily,
            NextOccurrence = fixedDate.AddDays(-6)
        };
        context.RecurringAchievements.AddRange(due, notDue);
        context.SaveChanges();

        var repo = new RecurringAchievementRepository(context);

        var result = (await repo.GetDueAsync(fixedDate)).ToList();

        Assert.Single(result);
        Assert.Equal(due.RA_Id, result[0].RA_Id);
    }
}