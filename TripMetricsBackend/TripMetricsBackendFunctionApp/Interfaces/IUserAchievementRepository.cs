using TripMetricsBackendFunctionApp.Models;

namespace TripMetricsBackendFunctionApp.Interfaces
{
    public interface IUserAchievementRepository
    {
        Task<UserAchievement> GetByIdsAsync(string userId, int achievementId);
        Task<IEnumerable<UserAchievement>> GetAllAsync();
        Task<IEnumerable<UserAchievement>> GetByUserIdAsync(string userId);
        Task AddAsync(UserAchievement userAchievement);
        Task AddRangeAsync(IEnumerable<UserAchievement> userAchievements);
        Task UpdateAsync(UserAchievement userAchievement);
        Task DeleteAsync(string userId, int achievementId);
        Task<int> CheckAndCreateAllUserAchievementsAsync();
        Task<int> CheckAndCreateUserAchievementsAsync(string userId);
        Task UpdateUserAchievementsProgressAsync(string userId);
        Task LockExpiredUserAchievementsAsync();
    }
}