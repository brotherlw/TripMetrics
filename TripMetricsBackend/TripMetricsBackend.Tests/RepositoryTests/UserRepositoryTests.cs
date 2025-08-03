using Microsoft.EntityFrameworkCore;

using TripMetricsBackendFunctionApp.Models;
using TripMetricsBackendFunctionApp.Repositories;

using Xunit;

namespace TripMetricsBackendFunctionApp.Tests.RepositoryTests;

public class UserRepositoryTests
{
    private DbContextOptions<AppDbContext> CreateNewContextOptions()
    {
        return new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
    }

    [Fact]
    public async Task AddAsync_AddsUser()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        var repo = new UserRepository(context);

        var user = new User { U_Id = "u1", Name = "Alice" };
        await repo.AddAsync(user);

        Assert.Equal(1, context.Users.Count());
        Assert.Equal("Alice", context.Users.Single().Name);
    }

    [Fact]
    public async Task AddAsync_AddsUser_WithMinimalData()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        var repo = new UserRepository(context);

        var user = new User { U_Id = "u2", Name = "Bob" };
        await repo.AddAsync(user);

        Assert.Single(context.Users);
        Assert.Equal("u2", context.Users.Single().U_Id);
    }

    [Fact]
    public async Task AddAsync_Throws_WhenUserWithSameIdExists()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        var repo = new UserRepository(context);

        var user1 = new User { U_Id = "u1", Name = "Alice" };
        var user2 = new User { U_Id = "u1", Name = "Bob" };
        await repo.AddAsync(user1);

        // Attempting to add a user with the same primary key should throw
        await Assert.ThrowsAsync<InvalidOperationException>(() => repo.AddAsync(user2));
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsUser_WhenExists()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        context.Users.Add(new User { U_Id = "u1", Name = "Alice" });
        context.SaveChanges();
        var repo = new UserRepository(context);

        var user = await repo.GetByIdAsync("u1");

        Assert.NotNull(user);
        Assert.Equal("Alice", user.Name);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNull_WhenNotExists()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        var repo = new UserRepository(context);

        var user = await repo.GetByIdAsync("notfound");

        Assert.Null(user);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllUsers()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        context.Users.AddRange(
            new User { U_Id = "u1", Name = "Alice" },
            new User { U_Id = "u2", Name = "Bob" }
        );
        context.SaveChanges();
        var repo = new UserRepository(context);

        var users = (await repo.GetAllAsync()).ToList();

        Assert.Equal(2, users.Count);
        Assert.Contains(users, u => u.Name == "Alice");
        Assert.Contains(users, u => u.Name == "Bob");
    }

    [Fact]
    public async Task UpdateAsync_UpdatesUser()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        context.Users.Add(new User { U_Id = "u1", Name = "Alice" });
        context.SaveChanges();
        var repo = new UserRepository(context);

        var user = await repo.GetByIdAsync("u1");
        user.Name = "Updated";
        await repo.UpdateAsync(user);

        var updated = await repo.GetByIdAsync("u1");
        Assert.Equal("Updated", updated.Name);
    }

    [Fact]
    public async Task DeleteAsync_RemovesUser_WhenExists()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        context.Users.Add(new User { U_Id = "u1", Name = "Alice" });
        context.SaveChanges();
        var repo = new UserRepository(context);

        await repo.DeleteAsync("u1");

        Assert.Empty(context.Users);
    }

    [Fact]
    public async Task DeleteAsync_DoesNothing_WhenNotExists()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        var repo = new UserRepository(context);

        await repo.DeleteAsync("notfound");

        Assert.Empty(context.Users);
    }

    [Fact]
    public async Task DeleteAsync_DoesNothing_WhenDatabaseIsEmpty()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        var repo = new UserRepository(context);

        await repo.DeleteAsync("anyid");

        Assert.Empty(context.Users);
    }

    [Fact]
    public async Task AddAsync_DefaultsIsOnlineToFalse()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        var repo = new UserRepository(context);

        var user = new User { U_Id = "u1", Name = "Alice" };
        await repo.AddAsync(user);

        var dbUser = context.Users.Single();
        Assert.False(dbUser.IsOnline);
    }

    [Fact]
    public async Task SetOnlineStatusAsync_UpdatesIsOnline()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        var repo = new UserRepository(context);

        var user = new User { U_Id = "u1", Name = "Alice" };
        await repo.AddAsync(user);

        await repo.SetOnlineStatusAsync("u1", true);
        var updated = await repo.GetByIdAsync("u1");
        Assert.True(updated.IsOnline);

        await repo.SetOnlineStatusAsync("u1", false);
        updated = await repo.GetByIdAsync("u1");
        Assert.False(updated.IsOnline);
    }

    [Fact]
    public async Task GetOnlineUserCountAsync_ReturnsCorrectCount()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        var repo = new UserRepository(context);

        var users = new[]
        {
            new User { U_Id = "u1", Name = "Alice", IsOnline = true },
            new User { U_Id = "u2", Name = "Bob", IsOnline = false },
            new User { U_Id = "u3", Name = "Charlie", IsOnline = true }
        };
        context.Users.AddRange(users);
        context.SaveChanges();

        var count = await repo.GetOnlineUserCountAsync();
        Assert.Equal(2, count);
    }
}