using TripMetricsBackendFunctionApp.Models;

namespace TripMetricsBackendFunctionApp.Interfaces
{
    public interface IAchievementRepository
    {
        Task<Achievement> GetByIdAsync(int id);
        Task<IEnumerable<Achievement>> GetAllAsync();
        Task AddAsync(Achievement achievement);
        Task AddRangeAsync(IEnumerable<Achievement> achievements);
        Task UpdateAsync(Achievement achievement);
        Task DeleteAsync(int id);
        Task<IEnumerable<Achievement>> GetByCategoryIdAsync(int categorieId);
        Task<Achievement> GetByNameAsync(string name);
        Task SetCategoryToNullForAchievementsAsync(int categorieId);
    }
}