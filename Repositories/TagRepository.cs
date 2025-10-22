using BusinessObjects.Models;
using DataAccessObjects;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Repositories
{
    public class TagRepository : ITagRepository
    {
        private readonly FUNewsManagement _db;

        public TagRepository(FUNewsManagement db)
        {
            _db = db;
        }

        public async Task<IEnumerable<Tag>> GetAllAsync() =>
            await _db.Tags.AsNoTracking().ToListAsync();

        public async Task<Tag?> GetByIdAsync(int id) =>
            await _db.Tags.FindAsync(id);

        public async Task<Tag?> FindByNameAsync(string name) =>
            await _db.Tags.FirstOrDefaultAsync(t => t.TagName == name);

        public async Task AddAsync(Tag tag)
        {
            await _db.Tags.AddAsync(tag);
            await _db.SaveChangesAsync();
        }
    }
}
