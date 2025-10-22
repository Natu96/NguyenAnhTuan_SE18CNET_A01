using BusinessObjects.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DataAccessObjects
{
    public class NewsDAO
    {
        private readonly FUNewsManagement _db;

        public NewsDAO(FUNewsManagement db) => _db = db;

        public Task<List<NewsArticle>> GetAllActiveAsync() =>
            _db.NewsArticles
               .Include(n => n.Category)
               .Include(n => n.CreatedBy)
               .Include(n => n.NewsTags).ThenInclude(nt => nt.Tag)
               .Where(n => n.NewsStatus == true)
               .OrderByDescending(n => n.CreatedDate)
               .ToListAsync();

        public Task<List<NewsArticle>> SearchActiveAsync(string query) =>
            _db.NewsArticles
               .Include(n => n.Category)
               .Include(n => n.CreatedBy)
               .Include(n => n.NewsTags).ThenInclude(nt => nt.Tag)
               .Where(n => n.NewsStatus == true &&
                           (n.NewsTitle.Contains(query) ||
                            n.Headline.Contains(query) ||
                            n.NewsContent.Contains(query)))
               .OrderByDescending(n => n.CreatedDate)
               .ToListAsync();

        public async Task<NewsArticle?> GetByIdAsync(int id)
        {
            var news = await _db.NewsArticles
                                .Include(n => n.Category)
                                .Include(n => n.CreatedBy)
                                .FirstOrDefaultAsync(n => n.NewsArticleId.ToString() == id.ToString());

            if (news != null)
            {
                news.NewsTags = await _db.NewsTags
                                        .Where(nt => nt.NewsArticleId == news.NewsArticleId.ToString())
                                        .Include(nt => nt.Tag)
                                        .ToListAsync();
            }

            return news;
        }

        public async Task AddAsync(NewsArticle news)
        {
            await _db.NewsArticles.AddAsync(news);
            await _db.SaveChangesAsync();
        }

        public async Task UpdateAsync(NewsArticle news)
        {
            _db.NewsArticles.Update(news);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            // Xóa các NewsTags liên quan
            var nts = _db.NewsTags.Where(nt => nt.NewsArticleId == id.ToString());
            _db.NewsTags.RemoveRange(nts);

            // Xóa bài viết
            var news = await _db.NewsArticles.FindAsync(id);
            if (news != null)
                _db.NewsArticles.Remove(news);

            await _db.SaveChangesAsync();
        }

        public Task<List<NewsArticle>> GetByAuthorAsync(int authorId) =>
            _db.NewsArticles
               .Where(n => n.CreatedById == authorId)
               .Include(n => n.Category)
               .OrderByDescending(n => n.CreatedDate)
               .ToListAsync();

        public Task<List<NewsArticle>> GetByDateRangeAsync(DateTime start, DateTime end) =>
            _db.NewsArticles
               .Where(n => n.CreatedDate >= start && n.CreatedDate <= end)
               .Include(n => n.CreatedBy)
               .Include(n => n.Category)
               .OrderByDescending(n => n.CreatedDate)
               .ToListAsync();
    }
}
