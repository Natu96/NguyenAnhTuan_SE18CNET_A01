using BusinessObjects.Models;
using Microsoft.EntityFrameworkCore;

namespace DataAccessObjects
{
    public class TagDAO
    {
        private readonly FUNewsManagement _db;

        public TagDAO(FUNewsManagement db)
        {
            _db = db;
        }

        public async Task<List<Tag>> GetAllAsync() =>
            await _db.Tags.AsNoTracking().ToListAsync();

        public async Task<Tag?> GetByNameAsync(string name) =>
            await _db.Tags.FirstOrDefaultAsync(t => t.TagName == name);

        public async Task<Tag> AddIfNotExistsAsync(string name)
        {
            var existing = await _db.Tags.FirstOrDefaultAsync(t => t.TagName == name);
            if (existing != null) return existing;

            var tag = new Tag { TagName = name };
            await _db.Tags.AddAsync(tag);
            await _db.SaveChangesAsync();
            return tag;
        }
    }
}
