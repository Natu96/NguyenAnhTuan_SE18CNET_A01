using BusinessObjects.Models;
using DataAccessObjects;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly CategoryDAO _dao;

        public CategoryRepository(CategoryDAO dao)
        {
            _dao = dao;
        }

        public async Task<IEnumerable<Category>> GetAllAsync()
        {
            return await _dao.GetAllAsync();
        }

        public async Task<Category?> GetByIdAsync(int id)
        {
            return await _dao.GetByIdAsync(id);
        }

        public async Task AddAsync(Category category)
        {
            await _dao.AddAsync(category);
        }

        public async Task UpdateAsync(Category category)
        {
            await _dao.UpdateAsync(category);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _dao.DeleteAsync(id);
        }
    }
}
