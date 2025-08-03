using Microsoft.EntityFrameworkCore;

using TripMetricsBackendFunctionApp.Models;
using TripMetricsBackendFunctionApp.Interfaces;

namespace TripMetricsBackendFunctionApp.Repositories
{
    public class FriendshipRepository : IFriendshipRepository
    {
        private readonly AppDbContext _context;

        public FriendshipRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Friendship> GetByIdsAsync(string user1Id, string user2Id)
        {
            return await _context.Friendships
                .FirstOrDefaultAsync(f =>
                    (f.User1_Id == user1Id && f.User2_Id == user2Id) ||
                    (f.User1_Id == user2Id && f.User2_Id == user1Id));
        }

        public async Task<IEnumerable<Friendship>> GetAllAsync()
        {
            return await _context.Friendships.ToListAsync();
        }

        public async Task<IEnumerable<Friendship>> GetByUserIdAsync(string userId) // Added
        {
            return await _context.Friendships
                .Where(f => f.User1_Id == userId || f.User2_Id == userId)
                .ToListAsync();
        }

        public async Task AddAsync(Friendship friendship)
        {
            var exists = await _context.Friendships
                .AnyAsync(f =>
                    (f.User1_Id == friendship.User1_Id && f.User2_Id == friendship.User2_Id) ||
                    (f.User1_Id == friendship.User2_Id && f.User2_Id == friendship.User1_Id));
            if (!exists)
            {
                await _context.Friendships.AddAsync(friendship);
                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteAsync(string user1Id, string user2Id)
        {
            // Now handles both (user1Id, user2Id) and (user2Id, user1Id)
            var friendship = await _context.Friendships
                .FirstOrDefaultAsync(f =>
                    (f.User1_Id == user1Id && f.User2_Id == user2Id) ||
                    (f.User1_Id == user2Id && f.User2_Id == user1Id));
            if (friendship != null)
            {
                _context.Friendships.Remove(friendship);
                await _context.SaveChangesAsync();
            }
        }
    }
}