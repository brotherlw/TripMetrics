using Microsoft.EntityFrameworkCore;

using TripMetricsBackendFunctionApp.Models;
using TripMetricsBackendFunctionApp.Repositories;

using Xunit;

namespace TripMetricsBackendFunctionApp.Tests.RepositoryTests;

public class FriendshipRepositoryTests
{
    private DbContextOptions<AppDbContext> CreateNewContextOptions()
    {
        return new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
    }

    [Fact]
    public async Task AddAsync_AddsFriendship()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        var repo = new FriendshipRepository(context);

        var friendship = new Friendship
        {
            User1_Id = "u1",
            User2_Id = "u2",
            CreatedAt = DateTime.UtcNow,
            InitiatorId = "u1"
        };
        await repo.AddAsync(friendship);

        var stored = context.Friendships.Single();
        Assert.Single(context.Friendships);
        Assert.Equal("u1", stored.User1_Id);
        Assert.Equal("u2", stored.User2_Id);
        Assert.Equal("u1", stored.InitiatorId);
        Assert.True((DateTime.UtcNow - stored.CreatedAt).TotalSeconds < 10);
    }

    [Fact]
    public async Task AddAsync_AllowsDuplicateFriendship()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        var repo = new FriendshipRepository(context);

        var friendship1 = new Friendship
        {
            User1_Id = "u1",
            User2_Id = "u2",
            CreatedAt = DateTime.UtcNow,
            InitiatorId = "u1"
        };
        var friendship2 = new Friendship
        {
            User1_Id = "u1",
            User2_Id = "u2",
            CreatedAt = DateTime.UtcNow,
            InitiatorId = "u1"
        };
        await repo.AddAsync(friendship1);
        await repo.AddAsync(friendship2);

        Assert.Equal(1, context.Friendships.Count());
    }

    [Fact]
    public async Task AddAsync_DoesNotAddDuplicateFriendship_SameOrder()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        var repo = new FriendshipRepository(context);

        var friendship1 = new Friendship
        {
            User1_Id = "u1",
            User2_Id = "u2",
            CreatedAt = DateTime.UtcNow,
            InitiatorId = "u1"
        };
        var friendship2 = new Friendship
        {
            User1_Id = "u1",
            User2_Id = "u2",
            CreatedAt = DateTime.UtcNow,
            InitiatorId = "u1"
        };
        await repo.AddAsync(friendship1);
        await repo.AddAsync(friendship2);

        Assert.Single(context.Friendships);
    }

    [Fact]
    public async Task AddAsync_DoesNotAddDuplicateFriendship_OppositeOrder()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        var repo = new FriendshipRepository(context);

        var friendship1 = new Friendship
        {
            User1_Id = "u1",
            User2_Id = "u2",
            CreatedAt = DateTime.UtcNow,
            InitiatorId = "u1"
        };
        var friendship2 = new Friendship
        {
            User1_Id = "u2",
            User2_Id = "u1",
            CreatedAt = DateTime.UtcNow,
            InitiatorId = "u2"
        };
        await repo.AddAsync(friendship1);
        await repo.AddAsync(friendship2);

        Assert.Single(context.Friendships);
    }

    [Fact]
    public async Task GetByIdsAsync_ReturnsFriendship_WhenExists()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        context.Friendships.Add(new Friendship
        {
            User1_Id = "u1",
            User2_Id = "u2",
            CreatedAt = DateTime.UtcNow,
            InitiatorId = "u1"
        });
        context.SaveChanges();
        var repo = new FriendshipRepository(context);

        var friendship = await repo.GetByIdsAsync("u1", "u2");

        Assert.NotNull(friendship);
        Assert.Equal("u1", friendship.User1_Id);
        Assert.Equal("u2", friendship.User2_Id);
    }

    [Fact]
    public async Task GetByIdsAsync_ReturnsFriendship_WhenOrderReversed()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        context.Friendships.Add(new Friendship
        {
            User1_Id = "u1",
            User2_Id = "u2",
            CreatedAt = DateTime.UtcNow,
            InitiatorId = "u1"
        });
        context.SaveChanges();
        var repo = new FriendshipRepository(context);

        var friendship = await repo.GetByIdsAsync("u2", "u1");

        Assert.NotNull(friendship);
        Assert.Equal("u1", friendship.User1_Id);
        Assert.Equal("u2", friendship.User2_Id);
    }

    [Fact]
    public async Task GetByIdsAsync_ReturnsNull_WhenNotExists()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        var repo = new FriendshipRepository(context);

        var friendship = await repo.GetByIdsAsync("u1", "u2");

        Assert.Null(friendship);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllFriendships()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        context.Friendships.AddRange(
            new Friendship
            {
                User1_Id = "u1",
                User2_Id = "u2",
                CreatedAt = DateTime.UtcNow,
                InitiatorId = "u1"
            },
            new Friendship
            {
                User1_Id = "u2",
                User2_Id = "u3",
                CreatedAt = DateTime.UtcNow,
                InitiatorId = "u2"
            }
        );
        context.SaveChanges();
        var repo = new FriendshipRepository(context);

        var friendships = (await repo.GetAllAsync()).ToList();

        Assert.Equal(2, friendships.Count);
    }

    [Fact]
    public async Task GetByUserIdAsync_ReturnsFriendshipsForUser()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        context.Friendships.AddRange(
            new Friendship
            {
                User1_Id = "u1",
                User2_Id = "u2",
                CreatedAt = DateTime.UtcNow,
                InitiatorId = "u1"
            },
            new Friendship
            {
                User1_Id = "u2",
                User2_Id = "u3",
                CreatedAt = DateTime.UtcNow,
                InitiatorId = "u2"
            }
        );
        context.SaveChanges();
        var repo = new FriendshipRepository(context);

        var friendships = (await repo.GetByUserIdAsync("u2")).ToList();

        Assert.Equal(2, friendships.Count);
    }

    [Fact]
    public async Task GetByUserIdAsync_ReturnsEmpty_WhenUserHasNoFriendships()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        context.Friendships.AddRange(
            new Friendship
            {
                User1_Id = "u1",
                User2_Id = "u2",
                CreatedAt = DateTime.UtcNow,
                InitiatorId = "u1"
            },
            new Friendship
            {
                User1_Id = "u2",
                User2_Id = "u3",
                CreatedAt = DateTime.UtcNow,
                InitiatorId = "u2"
            }
        );
        context.SaveChanges();
        var repo = new FriendshipRepository(context);

        var friendships = (await repo.GetByUserIdAsync("uX")).ToList();

        Assert.Empty(friendships);
    }

    [Fact]
    public async Task DeleteAsync_RemovesFriendship_WhenExists()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        context.Friendships.Add(new Friendship
        {
            User1_Id = "u1",
            User2_Id = "u2",
            CreatedAt = DateTime.UtcNow,
            InitiatorId = "u1"
        });
        context.SaveChanges();
        var repo = new FriendshipRepository(context);

        await repo.DeleteAsync("u1", "u2");

        Assert.Empty(context.Friendships);
    }

    [Fact]
    public async Task DeleteAsync_RemovesFriendship_WhenOrderReversed()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        context.Friendships.Add(new Friendship
        {
            User1_Id = "u1",
            User2_Id = "u2",
            CreatedAt = DateTime.UtcNow,
            InitiatorId = "u1"
        });
        context.SaveChanges();
        var repo = new FriendshipRepository(context);

        await repo.DeleteAsync("u2", "u1");

        Assert.Empty(context.Friendships);
    }

    [Fact]
    public async Task DeleteAsync_DoesNothing_WhenNotExists()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        var repo = new FriendshipRepository(context);

        await repo.DeleteAsync("u1", "u2");

        Assert.Empty(context.Friendships);
    }

    [Fact]
    public async Task DeleteAsync_DoesNothing_WhenSelfFriendshipNotExists()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        var repo = new FriendshipRepository(context);

        await repo.DeleteAsync("u1", "u1");

        Assert.Empty(context.Friendships);
    }

    [Fact]
    public async Task AddAsync_AddsSelfFriendship()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        var repo = new FriendshipRepository(context);

        var friendship = new Friendship
        {
            User1_Id = "u1",
            User2_Id = "u1",
            CreatedAt = DateTime.UtcNow,
            InitiatorId = "u1"
        };
        await repo.AddAsync(friendship);

        var stored = context.Friendships.Single();
        Assert.Single(context.Friendships);
        Assert.Equal("u1", stored.User1_Id);
        Assert.Equal("u1", stored.User2_Id);
        Assert.Equal("u1", stored.InitiatorId);
    }
}