using BusinessObjects.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DataAccessObjects
{
    public class CategoryDAO
    {
        private readonly FUNewsManagement _db;

        public CategoryDAO(FUNewsManagement db) => _db = db;

        public Task<List<Category>> GetAllAsync() =>
            _db.Categories.AsNoTracking().ToListAsync();

        public Task<Category?> GetByIdAsync(int id) =>
            _db.Categories.FindAsync(id).AsTask();

        public async Task AddAsync(Category c)
        {
            await _db.Categories.AddAsync(c);
            await _db.SaveChangesAsync();
        }

        public async Task UpdateAsync(Category c)
        {
            _db.Categories.Update(c);
            await _db.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            if (await _db.NewsArticles.AnyAsync(n => n.CategoryId == id))
                return false;

            var c = await _db.Categories.FindAsync(id);
            if (c == null) return false;

            _db.Categories.Remove(c);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
