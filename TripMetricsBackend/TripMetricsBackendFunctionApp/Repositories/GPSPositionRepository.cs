using Microsoft.EntityFrameworkCore;

using TripMetricsBackendFunctionApp.Models;
using TripMetricsBackendFunctionApp.Interfaces;

namespace TripMetricsBackendFunctionApp.Repositories
{
    public class GPSPositionRepository : IGPSPositionRepository
    {
        private readonly AppDbContext _context;

        public GPSPositionRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<GPSPosition> GetByIdAsync(int id)
        {
            return await _context.GPSPositions.FindAsync(id);
        }

        public async Task<IEnumerable<GPSPosition>> GetByLogbookIdAsync(int logbookId)
        {
            return await _context.GPSPositions
                .Where(g => g.DL_Id == logbookId)
                .ToListAsync();
        }

        public async Task<IEnumerable<GPSPosition>> GetByLogbookIdsAsync(IEnumerable<int> logbookIds)
        {
            if (logbookIds == null)
                return new List<GPSPosition>();

            var idList = logbookIds.Distinct().ToList();
            if (idList.Count == 0)
                return new List<GPSPosition>();

            return await _context.GPSPositions
                .Where(g => idList.Contains(g.DL_Id))
                .ToListAsync();
        }

        public async Task AddAsync(GPSPosition gpsPosition)
        {
            var exists = await _context.GPSPositions
                .AnyAsync(g => g.DL_Id == gpsPosition.DL_Id && g.Date_Time == gpsPosition.Date_Time);
            if (!exists)
            {
                await _context.GPSPositions.AddAsync(gpsPosition);
                await _context.SaveChangesAsync();
            }
        }

        public async Task AddRangeAsync(IEnumerable<GPSPosition> gpsPositions)
        {
            var toAdd = new List<GPSPosition>();
            foreach (var gps in gpsPositions)
            {
                var exists = await _context.GPSPositions
                    .AnyAsync(g => g.DL_Id == gps.DL_Id && g.Date_Time == gps.Date_Time);
                if (!exists)
                {
                    toAdd.Add(gps);
                }
            }
            if (toAdd.Count > 0)
            {
                await _context.GPSPositions.AddRangeAsync(toAdd);
                await _context.SaveChangesAsync();
            }
        }

        public async Task UpdateAsync(GPSPosition gpsPosition)
        {
            _context.GPSPositions.Update(gpsPosition);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var gpsPosition = await GetByIdAsync(id);
            if (gpsPosition != null)
            {
                _context.GPSPositions.Remove(gpsPosition);
                await _context.SaveChangesAsync();
            }
        }
    }
}