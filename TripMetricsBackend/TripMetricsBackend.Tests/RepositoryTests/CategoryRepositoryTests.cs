using Microsoft.EntityFrameworkCore;

using TripMetricsBackendFunctionApp.Models;
using TripMetricsBackendFunctionApp.Repositories;

using Xunit;

namespace TripMetricsBackendFunctionApp.Tests.RepositoryTests;

public class CategoryRepositoryTests
{
    private DbContextOptions<AppDbContext> CreateNewContextOptions()
    {
        return new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
    }

    [Fact]
    public async Task AddAsync_AddsCategory()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        var repo = new CategoryRepository(context);

        var category = new Category { Description = "TestCat" };
        await repo.AddAsync(category);

        Assert.Single(context.Categories);
        Assert.Equal("TestCat", context.Categories.Single().Description);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsCategory_WhenExists()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        var category = new Category { Description = "TestCat" };
        context.Categories.Add(category);
        context.SaveChanges();
        var repo = new CategoryRepository(context);

        var result = await repo.GetByIdAsync(category.C_Id);

        Assert.NotNull(result);
        Assert.Equal("TestCat", result.Description);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNull_WhenNotExists()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        var repo = new CategoryRepository(context);

        var result = await repo.GetByIdAsync(999);

        Assert.Null(result);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllCategories()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        context.Categories.AddRange(
            new Category { Description = "Cat1" },
            new Category { Description = "Cat2" }
        );
        context.SaveChanges();
        var repo = new CategoryRepository(context);

        var categories = (await repo.GetAllAsync()).ToList();

        Assert.Equal(2, categories.Count);
    }

    [Fact]
    public async Task DeleteAsync_RemovesCategory_WhenExists()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        var category = new Category { Description = "Cat1" };
        context.Categories.Add(category);
        context.SaveChanges();
        var repo = new CategoryRepository(context);

        await repo.DeleteAsync(category.C_Id);

        Assert.Empty(context.Categories);
    }

    [Fact]
    public async Task DeleteAsync_DoesNothing_WhenNotExists()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        var repo = new CategoryRepository(context);

        await repo.DeleteAsync(999);

        Assert.Empty(context.Categories);
    }

    [Fact]
    public async Task GetByDescriptionAsync_ReturnsCategory_CaseInsensitive()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        context.Categories.Add(new Category { Description = "TestCat" });
        context.SaveChanges();
        var repo = new CategoryRepository(context);

        var result = await repo.GetByDescriptionAsync("testcat");

        Assert.NotNull(result);
        Assert.Equal("TestCat", result.Description);
    }

    [Fact]
    public async Task GetByDescriptionAsync_ReturnsCategory_IgnoresCaseAndWhitespace()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        context.Categories.Add(new Category { Description = "  TestCat  " });
        context.SaveChanges();
        var repo = new CategoryRepository(context);

        var result = await repo.GetByDescriptionAsync("testcat");
        Assert.NotNull(result);

        result = await repo.GetByDescriptionAsync("  TESTCAT  ");
        Assert.NotNull(result);

        // The repository trims, so whitespace is ignored
        result = await repo.GetByDescriptionAsync("TestCat");
        Assert.NotNull(result);

        result = await repo.GetByDescriptionAsync("TestCat ");
        Assert.NotNull(result);
    }

    [Fact]
    public async Task GetByDescriptionAsync_ReturnsNull_WhenNotExists()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        var repo = new CategoryRepository(context);

        var result = await repo.GetByDescriptionAsync("notfound");

        Assert.Null(result);
    }

    [Fact]
    public async Task AddRangeAsync_AddsMultipleCategories()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        var repo = new CategoryRepository(context);

        var categories = new[]
        {
            new Category { Description = "Cat1" },
            new Category { Description = "Cat2" }
        };

        await repo.AddRangeAsync(categories);

        Assert.Equal(2, context.Categories.Count());
        Assert.Contains(context.Categories, c => c.Description == "Cat1");
        Assert.Contains(context.Categories, c => c.Description == "Cat2");
    }
}