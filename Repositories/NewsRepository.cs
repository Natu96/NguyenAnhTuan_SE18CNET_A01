using BusinessObjects.Models;
using DataAccessObjects;
using Microsoft.EntityFrameworkCore;


namespace Repositories
{
    public class NewsRepository : INewsRepository
    {
        private readonly FUNewsManagement _db;
        public NewsRepository(FUNewsManagement db) { _db = db; }

        public async Task AddAsync(NewsArticle news)
        {
            await _db.NewsArticles.AddAsync(news);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            string articleIdStr = id.ToString(); // convert int -> string

            // Xóa các NewsTags liên quan
            var nts = _db.NewsTags.Where(nt => nt.NewsArticleId == articleIdStr);
            _db.NewsTags.RemoveRange(nts);

            // Xóa bài viết
            var news = await _db.NewsArticles.FindAsync(id);
            if (news != null)
                _db.NewsArticles.Remove(news);

            await _db.SaveChangesAsync();
        }



        public async Task<IEnumerable<NewsArticle>> GetActiveAsync()
        {
            return await _db.NewsArticles.Include(n => n.Category).Include(n => n.CreatedBy).Include(n => n.NewsTags).ThenInclude(nt => nt.Tag)
                           .Where(n => n.NewsStatus == true).OrderByDescending(n => n.CreatedDate).ToListAsync();
        }

        public async Task<NewsArticle?> GetByIdAsync(int id)
        {
            var news = await _db.NewsArticles
                                .Include(n => n.Category)
                                .Include(n => n.CreatedBy)
                                .FirstOrDefaultAsync(n => n.NewsArticleId == id.ToString());

            if (news != null)
                news.NewsTags = await _db.NewsTags
                                         .Where(nt => nt.NewsArticleId == id.ToString())
                                         .Include(nt => nt.Tag)
                                         .ToListAsync();

            return news;
        }
        public async Task<IEnumerable<NewsArticle>> SearchActiveAsync(string keyword)
        {
            return await _db.NewsArticles.Include(n => n.Category).Include(n => n.CreatedBy).Include(n => n.NewsTags).ThenInclude(nt => nt.Tag)
                .Where(n => n.NewsStatus == true && (n.NewsTitle.Contains(keyword) || n.Headline.Contains(keyword) || n.NewsContent.Contains(keyword)))
                .OrderByDescending(n => n.CreatedDate).ToListAsync();
        }

        public async Task UpdateAsync(NewsArticle news)
        {
            _db.NewsArticles.Update(news);
            await _db.SaveChangesAsync();
        }

        public async Task<IEnumerable<NewsArticle>> GetByAuthorAsync(int authorId)
        {
            return await _db.NewsArticles.Where(n => n.CreatedById == authorId).Include(n => n.Category).Include(n => n.NewsTags).ThenInclude(nt => nt.Tag).OrderByDescending(n => n.CreatedDate).ToListAsync();
        }

        public async Task<IEnumerable<NewsArticle>> GetByDateRangeAsync(DateTime start, DateTime end)
        {
            return await _db.NewsArticles.Where(n => n.CreatedDate >= start && n.CreatedDate <= end)
                       .Include(n => n.CreatedBy).Include(n => n.Category).OrderByDescending(n => n.CreatedDate).ToListAsync();
        }
    }
}
