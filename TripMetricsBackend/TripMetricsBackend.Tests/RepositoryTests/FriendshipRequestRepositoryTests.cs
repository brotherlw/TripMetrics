using Microsoft.EntityFrameworkCore;
using TripMetricsBackendFunctionApp.Models;
using TripMetricsBackendFunctionApp;
using TripMetricsBackendFunctionApp.Repositories;
using Xunit;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace TripMetricsBackendFunctionApp.Tests.RepositoryTests;

public class FriendshipRequestRepositoryTests
{
    private DbContextOptions<AppDbContext> CreateNewContextOptions()
    {
        return new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
    }

    [Fact]
    public async Task AddAsync_AddsRequest()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        var repo = new FriendshipRequestRepository(context);

        var request = new FriendshipRequest
        {
            RequesterId = "u1",
            ReceiverId = "u2",
            Status = FriendshipRequestStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };
        await repo.AddAsync(request);

        Assert.Single(context.Set<FriendshipRequest>());
        Assert.Equal("u1", context.Set<FriendshipRequest>().Single().RequesterId);
        Assert.Equal("u2", context.Set<FriendshipRequest>().Single().ReceiverId);
    }

    [Fact]
    public async Task GetOpenRequestsForUserAsync_ReturnsPendingRequests()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        context.FriendshipRequests.AddRange(
            new FriendshipRequest { RequesterId = "u1", ReceiverId = "u2", Status = FriendshipRequestStatus.Pending, CreatedAt = DateTime.UtcNow },
            new FriendshipRequest { RequesterId = "u3", ReceiverId = "u2", Status = FriendshipRequestStatus.Accepted, CreatedAt = DateTime.UtcNow }
        );
        context.SaveChanges();
        var repo = new FriendshipRequestRepository(context);

        var open = (await repo.GetOpenRequestsForUserAsync("u2")).ToList();

        Assert.Single(open);
        Assert.Equal("u1", open[0].RequesterId);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsCorrectRequest()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        var req = new FriendshipRequest { RequesterId = "u1", ReceiverId = "u2", Status = FriendshipRequestStatus.Pending, CreatedAt = DateTime.UtcNow };
        context.FriendshipRequests.Add(req);
        context.SaveChanges();
        var repo = new FriendshipRequestRepository(context);

        var found = await repo.GetByIdAsync(req.Id);

        Assert.NotNull(found);
        Assert.Equal("u1", found.RequesterId);
    }

    [Fact]
    public async Task UpdateStatusAsync_UpdatesStatus()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        var req = new FriendshipRequest { RequesterId = "u1", ReceiverId = "u2", Status = FriendshipRequestStatus.Pending, CreatedAt = DateTime.UtcNow };
        context.FriendshipRequests.Add(req);
        context.SaveChanges();
        var repo = new FriendshipRequestRepository(context);

        await repo.UpdateStatusAsync(req.Id, FriendshipRequestStatus.Accepted);

        Assert.Equal(FriendshipRequestStatus.Accepted, context.FriendshipRequests.Single().Status);
    }

    [Fact]
    public async Task ExistsPendingRequestAsync_ReturnsTrueIfExists()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        context.FriendshipRequests.Add(new FriendshipRequest
        {
            RequesterId = "u1",
            ReceiverId = "u2",
            Status = FriendshipRequestStatus.Pending,
            CreatedAt = DateTime.UtcNow
        });
        context.SaveChanges();
        var repo = new FriendshipRequestRepository(context);

        var exists = await repo.ExistsPendingRequestAsync("u1", "u2");
        var existsReverse = await repo.ExistsPendingRequestAsync("u2", "u1");

        Assert.True(exists);
        Assert.True(existsReverse);
    }

    [Fact]
    public async Task ExistsPendingRequestAsync_ReturnsFalseIfNotPending()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        context.FriendshipRequests.Add(new FriendshipRequest
        {
            RequesterId = "u1",
            ReceiverId = "u2",
            Status = FriendshipRequestStatus.Accepted,
            CreatedAt = DateTime.UtcNow
        });
        context.SaveChanges();
        var repo = new FriendshipRequestRepository(context);

        var exists = await repo.ExistsPendingRequestAsync("u1", "u2");

        Assert.False(exists);
    }

    [Fact]
    public async Task GetOldRequestsAsync_ReturnsOldRequests()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        var oldDate = DateTime.UtcNow.AddDays(-40);
        context.FriendshipRequests.AddRange(
            new FriendshipRequest { RequesterId = "u1", ReceiverId = "u2", Status = FriendshipRequestStatus.Pending, CreatedAt = oldDate },
            new FriendshipRequest { RequesterId = "u3", ReceiverId = "u4", Status = FriendshipRequestStatus.Denied, CreatedAt = oldDate },
            new FriendshipRequest { RequesterId = "u5", ReceiverId = "u6", Status = FriendshipRequestStatus.Accepted, CreatedAt = oldDate }
        );
        context.SaveChanges();
        var repo = new FriendshipRequestRepository(context);

        var old = (await repo.GetOldRequestsAsync(DateTime.UtcNow.AddDays(-30))).ToList();

        Assert.Equal(2, old.Count);
        Assert.All(old, r => Assert.True(r.Status == FriendshipRequestStatus.Pending || r.Status == FriendshipRequestStatus.Denied));
    }

    [Fact]
    public async Task GetSentRequestsForUserAsync_ReturnsSentRequests()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        context.FriendshipRequests.AddRange(
            new FriendshipRequest { RequesterId = "u1", ReceiverId = "u2", Status = FriendshipRequestStatus.Pending, CreatedAt = DateTime.UtcNow },
            new FriendshipRequest { RequesterId = "u1", ReceiverId = "u3", Status = FriendshipRequestStatus.Denied, CreatedAt = DateTime.UtcNow },
            new FriendshipRequest { RequesterId = "u2", ReceiverId = "u1", Status = FriendshipRequestStatus.Pending, CreatedAt = DateTime.UtcNow }
        );
        context.SaveChanges();
        var repo = new FriendshipRequestRepository(context);

        var sent = (await repo.GetSentRequestsForUserAsync("u1")).ToList();

        Assert.Equal(2, sent.Count);
        Assert.All(sent, r => Assert.Equal("u1", r.RequesterId));
    }

    [Fact]
    public async Task DeleteAsync_RemovesRequest()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        var req = new FriendshipRequest { RequesterId = "u1", ReceiverId = "u2", Status = FriendshipRequestStatus.Pending, CreatedAt = DateTime.UtcNow };
        context.FriendshipRequests.Add(req);
        context.SaveChanges();
        var repo = new FriendshipRequestRepository(context);

        await repo.DeleteAsync(req.Id);

        Assert.Empty(context.FriendshipRequests);
    }

    [Fact]
    public async Task DeleteAsync_DoesNothingIfNotExists()
    {
        var options = CreateNewContextOptions();
        using var context = new AppDbContext(options);
        var repo = new FriendshipRequestRepository(context);

        await repo.DeleteAsync(999);

        Assert.Empty(context.FriendshipRequests);
    }
}