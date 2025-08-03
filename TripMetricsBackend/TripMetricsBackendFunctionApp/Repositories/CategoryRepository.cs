using Microsoft.EntityFrameworkCore;

using TripMetricsBackendFunctionApp.Models;
using TripMetricsBackendFunctionApp.Interfaces;

namespace TripMetricsBackendFunctionApp.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly AppDbContext _context;

        public CategoryRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Category> GetByIdAsync(int id)
        {
            return await _context.Categories.FindAsync(id);
        }

        public async Task<IEnumerable<Category>> GetAllAsync()
        {
            return await _context.Categories.ToListAsync();
        }

        public async Task AddAsync(Category categorie)
        {
            await _context.Categories.AddAsync(categorie);
            await _context.SaveChangesAsync();
        }

        public async Task AddRangeAsync(IEnumerable<Category> categories)
        {
            await _context.Categories.AddRangeAsync(categories);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Category categorie)
        {
            _context.Categories.Update(categorie);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var categorie = await GetByIdAsync(id);
            if (categorie != null)
            {
                _context.Categories.Remove(categorie);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<Category> GetByDescriptionAsync(string description)
        {
            return await _context.Categories
                .FirstOrDefaultAsync(c => c.Description.Trim().ToLower() == description.Trim().ToLower());
        }
    }
}