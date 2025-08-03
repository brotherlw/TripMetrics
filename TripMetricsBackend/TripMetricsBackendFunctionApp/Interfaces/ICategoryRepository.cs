using TripMetricsBackendFunctionApp.Models;

namespace TripMetricsBackendFunctionApp.Interfaces
{
    public interface ICategoryRepository
    {
        Task<Category> GetByIdAsync(int id);
        Task<IEnumerable<Category>> GetAllAsync();
        Task AddAsync(Category categorie);
        Task AddRangeAsync(IEnumerable<Category> categories);
        Task UpdateAsync(Category categorie);
        Task DeleteAsync(int id);
        Task<Category> GetByDescriptionAsync(string description); // Added for efficient lookup
    }
}