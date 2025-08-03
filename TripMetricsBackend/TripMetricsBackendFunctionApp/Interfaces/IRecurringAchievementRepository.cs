using TripMetricsBackendFunctionApp.Models;

namespace TripMetricsBackendFunctionApp.Interfaces
{
    public interface IRecurringAchievementRepository
    {
        Task<RecurringAchievement> GetByIdAsync(int id);
        Task<IEnumerable<RecurringAchievement>> GetAllAsync();
        Task AddAsync(RecurringAchievement recurringAchievement);
        Task AddRangeAsync(IEnumerable<RecurringAchievement> recurringAchievements);
        Task UpdateAsync(RecurringAchievement recurringAchievement);
        Task DeleteAsync(int id);
        Task<IEnumerable<RecurringAchievement>> GetDueAsync(DateOnly fixedDate);
    }
}