using Microsoft.EntityFrameworkCore;

using TripMetricsBackendFunctionApp.Interfaces;
using TripMetricsBackendFunctionApp.Models;

namespace TripMetricsBackendFunctionApp.Repositories
{
    public class RecurringAchievementRepository : IRecurringAchievementRepository
    {
        private readonly AppDbContext _context;

        public RecurringAchievementRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<RecurringAchievement> GetByIdAsync(int id)
        {
            return await _context.RecurringAchievements
                .Include(r => r.Achievement)
                .ThenInclude(a => a.Category)
                .FirstOrDefaultAsync(r => r.RA_Id == id);
        }

        public async Task<IEnumerable<RecurringAchievement>> GetAllAsync()
        {
            return await _context.RecurringAchievements
                .Include(r => r.Achievement)
                .ThenInclude(a => a.Category)
                .ToListAsync();
        }

        public async Task AddAsync(RecurringAchievement recurringAchievement)
        {
            // Ensure all required properties are set before adding
            await _context.RecurringAchievements.AddAsync(recurringAchievement);
            await _context.SaveChangesAsync();
        }

        public async Task AddRangeAsync(IEnumerable<RecurringAchievement> recurringAchievements)
        {
            await _context.RecurringAchievements.AddRangeAsync(recurringAchievements);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(RecurringAchievement recurringAchievement)
        {
            _context.RecurringAchievements.Update(recurringAchievement);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.RecurringAchievements.FindAsync(id);
            if (entity != null)
            {
                _context.RecurringAchievements.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<RecurringAchievement>> GetDueAsync(DateOnly fixedDate)
        {
            return await _context.RecurringAchievements
                .Include(r => r.Achievement)
                .ThenInclude(a => a.Category)
                .Where(r =>
                    r.NextOccurrence <= fixedDate &&
                    r.StartDate <= fixedDate &&
                    r.EndDate >= fixedDate)
                .ToListAsync();
        }
    }
}