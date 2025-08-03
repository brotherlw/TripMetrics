using Microsoft.EntityFrameworkCore;
using TripMetricsBackendFunctionApp.Models;
using TripMetricsBackendFunctionApp.Interfaces;
using TripMetricsBackendFunctionApp;

public class FriendshipRequestRepository : IFriendshipRequestRepository
{
    private readonly AppDbContext _context;
    public FriendshipRequestRepository(AppDbContext context) => _context = context;

    public async Task AddAsync(FriendshipRequest request)
    {
        await _context.AddAsync(request);
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<FriendshipRequest>> GetOpenRequestsForUserAsync(string userId)
    {
        return await _context.Set<FriendshipRequest>()
            .Where(r => r.ReceiverId == userId && r.Status == FriendshipRequestStatus.Pending)
            .ToListAsync();
    }

    public async Task<FriendshipRequest> GetByIdAsync(int id)
    {
        return await _context.Set<FriendshipRequest>().FindAsync(id);
    }

    public async Task UpdateStatusAsync(int id, FriendshipRequestStatus status)
    {
        var req = await GetByIdAsync(id);
        if (req != null)
        {
            req.Status = status;
            await _context.SaveChangesAsync();
        }
    }

    public async Task<bool> ExistsPendingRequestAsync(string requesterId, string receiverId)
    {
        return await _context.Set<FriendshipRequest>().AnyAsync(r =>
            ((r.RequesterId == requesterId && r.ReceiverId == receiverId) ||
             (r.RequesterId == receiverId && r.ReceiverId == requesterId)) &&
            r.Status == FriendshipRequestStatus.Pending);
    }

    public async Task<IEnumerable<FriendshipRequest>> GetOldRequestsAsync(DateTime cutoff)
    {
        return await _context.Set<FriendshipRequest>()
            .Where(r => (r.Status == FriendshipRequestStatus.Denied || r.Status == FriendshipRequestStatus.Pending)
                        && r.CreatedAt < cutoff)
            .ToListAsync();
    }

    public async Task<IEnumerable<FriendshipRequest>> GetSentRequestsForUserAsync(string userId)
    {
        return await _context.Set<FriendshipRequest>()
            .Where(r => r.RequesterId == userId)
            .ToListAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var req = await GetByIdAsync(id);
        if (req != null)
        {
            _context.Remove(req);
            await _context.SaveChangesAsync();
        }
    }
}