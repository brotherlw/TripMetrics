using TripMetricsBackendFunctionApp.Models;

namespace TripMetricsBackendFunctionApp.Interfaces
{
    public interface IFriendshipRepository
    {
        Task<Friendship> GetByIdsAsync(string user1Id, string user2Id);
        Task<IEnumerable<Friendship>> GetAllAsync();
        Task<IEnumerable<Friendship>> GetByUserIdAsync(string userId);
        Task AddAsync(Friendship friendship);
        Task DeleteAsync(string user1Id, string user2Id);
    }
}