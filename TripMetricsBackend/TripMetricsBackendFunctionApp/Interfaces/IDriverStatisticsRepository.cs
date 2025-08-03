using System.Collections.Generic;
using System.Threading.Tasks;
using TripMetricsBackendFunctionApp.Models;

namespace TripMetricsBackendFunctionApp.Interfaces
{
    public interface IDriverStatisticsRepository
    {
        Task<DriverStatistics> GetByUserIdAsync(string userId);
        Task<IEnumerable<DriverStatistics>> GetAllAsync();
        Task AddAsync(DriverStatistics statistics);
        Task UpdateAsync(DriverStatistics statistics);
        Task DeleteAsync(string userId);
    }
}