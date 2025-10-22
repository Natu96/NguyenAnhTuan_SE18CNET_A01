using BusinessObjects.Models;
using Repositories;
using DataAccessObjects;
using Microsoft.EntityFrameworkCore;


namespace Services
{
    public class NewsService : INewsService
    {
        private readonly INewsRepository _repo;
        private readonly FUNewsManagement _db;

        public NewsService(INewsRepository repo, FUNewsManagement db)
        {
            _repo = repo;
            _db = db;
        }

        public async Task CreateAsync(NewsArticle news, IEnumerable<string> tags)
        {
            await _repo.AddAsync(news);

            if (tags != null)
            {
                foreach (var t in tags.Select(x => x.Trim()).Where(x => !string.IsNullOrEmpty(x)))
                {
                    var existTag = await _db.Tags.FirstOrDefaultAsync(tt => tt.TagName == t);
                    if (existTag == null)
                    {
                        existTag = new Tag { TagName = t };
                        _db.Tags.Add(existTag);
                        await _db.SaveChangesAsync();
                    }

                    _db.NewsTags.Add(new NewsTag
                    {
                        NewsArticleId = news.NewsArticleId,
                        TagId = existTag.TagId
                    });
                }

                await _db.SaveChangesAsync();
            }
        }

        public async Task UpdateAsync(NewsArticle news, IEnumerable<string>? tags = null)
        {
            _db.NewsArticles.Update(news);

            if (tags != null)
            {
                string articleIdStr = news.NewsArticleId.ToString();

                // Xóa tag cũ
                _db.NewsTags.RemoveRange(_db.NewsTags.Where(nt => nt.NewsArticleId == articleIdStr));

                // Thêm tag mới
                foreach (var t in tags.Select(x => x.Trim()).Where(x => !string.IsNullOrEmpty(x)))
                {
                    var tag = await _db.Tags.FirstOrDefaultAsync(tt => tt.TagName == t)
                              ?? new Tag { TagName = t };
                    if (tag.TagId == 0) _db.Tags.Add(tag);

                    _db.NewsTags.Add(new NewsTag
                    {
                        NewsArticleId = articleIdStr,
                        TagId = tag.TagId
                    });
                }
            }

            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            string articleIdStr = id.ToString();

            // Xóa NewsTags liên quan
            _db.NewsTags.RemoveRange(_db.NewsTags.Where(nt => nt.NewsArticleId == articleIdStr));

            // Xóa bài viết
            var news = await _db.NewsArticles.FindAsync(id);
            if (news != null) _db.NewsArticles.Remove(news);

            await _db.SaveChangesAsync();
        }
        public async Task<NewsArticle> GetByIdAsync(int id)
        {
            return await _repo.GetByIdAsync(id);
        }

        public async Task<IEnumerable<NewsArticle>> GetActiveAsync()
        {
            return await _repo.GetActiveAsync();
        }

        public async Task<IEnumerable<NewsArticle>> GetByAuthorAsync(int authorId)
        {
            return await _repo.GetByAuthorAsync(authorId);
        }

        public async Task<IEnumerable<NewsArticle>> GetByDateRangeAsync(DateTime start, DateTime end)
        {
            return await _repo.GetByDateRangeAsync(start, end);
        }

        public async Task<IEnumerable<NewsArticle>> SearchActiveAsync(string keyword)
        {
            return await _repo.SearchActiveAsync(keyword);
        }
    }
}
