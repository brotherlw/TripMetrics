using Microsoft.EntityFrameworkCore;

using TripMetricsBackendFunctionApp.Models;
using TripMetricsBackendFunctionApp.Interfaces;

namespace TripMetricsBackendFunctionApp.Repositories
{
    public class DriverLogbookRepository : IDriverLogbookRepository
    {
        private readonly AppDbContext _context;

        public DriverLogbookRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<DriverLogbook> GetByIdAsync(int id)
        {
            return await _context.DriverLogbooks
                .Include(d => d.GPSPositions)
                .FirstOrDefaultAsync(d => d.DL_Id == id);
        }

        public async Task<IEnumerable<DriverLogbook>> GetByUserIdAsync(string userId)
        {
            return await _context.DriverLogbooks
                .Include(d => d.GPSPositions)
                .Where(d => d.U_Id == userId)
                .ToListAsync();
        }

        public async Task AddAsync(DriverLogbook logbook)
        {
            await _context.DriverLogbooks.AddAsync(logbook);
            await _context.SaveChangesAsync();

            // Update user achievements progress
        }

        public async Task UpdateAsync(DriverLogbook logbook)
        {
            _context.DriverLogbooks.Update(logbook);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var logbook = await GetByIdAsync(id);
            if (logbook != null)
            {
                _context.DriverLogbooks.Remove(logbook);
                await _context.SaveChangesAsync();
            }
        }
    }
}