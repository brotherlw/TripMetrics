using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TripMetricsBackendFunctionApp.Interfaces;
using TripMetricsBackendFunctionApp.Models;

namespace TripMetricsBackendFunctionApp.Repositories
{
    public class DriverStatisticsRepository : IDriverStatisticsRepository
    {
        private readonly AppDbContext _context;

        public DriverStatisticsRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<DriverStatistics> GetByUserIdAsync(string userId)
        {
            return await _context.Set<DriverStatistics>()
                .Include(ds => ds.User)
                .FirstOrDefaultAsync(ds => ds.U_Id == userId);
        }

        public async Task<IEnumerable<DriverStatistics>> GetAllAsync()
        {
            return await _context.Set<DriverStatistics>()
                .Include(ds => ds.User)
                .ToListAsync();
        }

        public async Task AddAsync(DriverStatistics statistics)
        {
            await _context.Set<DriverStatistics>().AddAsync(statistics);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(DriverStatistics statistics)
        {
            _context.Set<DriverStatistics>().Update(statistics);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(string userId)
        {
            var entity = await GetByUserIdAsync(userId);
            if (entity != null)
            {
                _context.Set<DriverStatistics>().Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}