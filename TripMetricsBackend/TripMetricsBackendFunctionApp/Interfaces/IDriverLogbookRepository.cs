using TripMetricsBackendFunctionApp.Models;

namespace TripMetricsBackendFunctionApp.Interfaces
{
    public interface IDriverLogbookRepository
    {
        Task<DriverLogbook> GetByIdAsync(int id);
        Task<IEnumerable<DriverLogbook>> GetByUserIdAsync(string userId);
        Task AddAsync(DriverLogbook logbook);
        Task UpdateAsync(DriverLogbook logbook);
        Task DeleteAsync(int id);
    }
}