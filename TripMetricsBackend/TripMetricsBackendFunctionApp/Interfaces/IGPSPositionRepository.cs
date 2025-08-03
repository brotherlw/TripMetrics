using TripMetricsBackendFunctionApp.Models;

namespace TripMetricsBackendFunctionApp.Interfaces
{
    public interface IGPSPositionRepository
    {
        Task<GPSPosition> GetByIdAsync(int id);
        Task<IEnumerable<GPSPosition>> GetByLogbookIdAsync(int logbookId);
        Task<IEnumerable<GPSPosition>> GetByLogbookIdsAsync(IEnumerable<int> logbookIds);
        Task AddAsync(GPSPosition gpsPosition);
        Task AddRangeAsync(IEnumerable<GPSPosition> gpsPositions);
        Task UpdateAsync(GPSPosition gpsPosition);
        Task DeleteAsync(int id);
    }
}