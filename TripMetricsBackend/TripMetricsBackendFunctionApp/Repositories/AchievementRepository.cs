using Microsoft.EntityFrameworkCore;

using TripMetricsBackendFunctionApp.Models;
using TripMetricsBackendFunctionApp.Interfaces;

namespace TripMetricsBackendFunctionApp.Repositories
{
    public class AchievementRepository : IAchievementRepository
    {
        private readonly AppDbContext _context;

        public AchievementRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Achievement> GetByIdAsync(int id)
        {
            return await _context.Achievements.FindAsync(id);
        }

        public async Task<IEnumerable<Achievement>> GetAllAsync()
        {
            return await _context.Achievements.ToListAsync();
        }

        public async Task AddAsync(Achievement achievement)
        {
            await _context.Achievements.AddAsync(achievement);
            await _context.SaveChangesAsync();
        }

        public async Task AddRangeAsync(IEnumerable<Achievement> achievements)
        {
            await _context.Achievements.AddRangeAsync(achievements);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Achievement achievement)
        {
            _context.Achievements.Update(achievement);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var achievement = await GetByIdAsync(id);
            if (achievement != null)
            {
                _context.Achievements.Remove(achievement);
                await _context.SaveChangesAsync();
            }
        }

        // New: Get all achievements for a given category
        public async Task<IEnumerable<Achievement>> GetByCategoryIdAsync(int categorieId)
        {
            return await _context.Achievements
                .Where(a => a.Category_Id == categorieId)
                .ToListAsync();
        }

        // New: Get achievement by name
        public async Task<Achievement> GetByNameAsync(string name)
        {
            return await _context.Achievements
                .FirstOrDefaultAsync(a => a.Name == name);
        }

        // New: Set Category_Id to null for all achievements in a category (if nullable)
        public async Task SetCategoryToNullForAchievementsAsync(int categorieId)
        {
            var achievements = await _context.Achievements
                .Where(a => a.Category_Id == categorieId)
                .ToListAsync();

            foreach (var achievement in achievements)
            {
                achievement.Category_Id = 0; // or null if nullable
            }
            await _context.SaveChangesAsync();
        }
    }
}