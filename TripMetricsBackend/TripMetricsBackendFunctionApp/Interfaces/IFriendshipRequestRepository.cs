using TripMetricsBackendFunctionApp.Models;

public interface IFriendshipRequestRepository
{
    Task AddAsync(FriendshipRequest request);
    Task<IEnumerable<FriendshipRequest>> GetOpenRequestsForUserAsync(string userId);
    Task<FriendshipRequest> GetByIdAsync(int id);
    Task UpdateStatusAsync(int id, FriendshipRequestStatus status);
    Task<bool> ExistsPendingRequestAsync(string requesterId, string receiverId);
    Task<IEnumerable<FriendshipRequest>> GetOldRequestsAsync(DateTime cutoff);
    Task DeleteAsync(int id);
    Task<IEnumerable<FriendshipRequest>> GetSentRequestsForUserAsync(string userId);
}