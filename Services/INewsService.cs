using BusinessObjects.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Services
{
    public interface INewsService
    {
        Task<IEnumerable<NewsArticle>> GetActiveAsync();
        Task<IEnumerable<NewsArticle>> SearchActiveAsync(string keyword);
        Task<NewsArticle> GetByIdAsync(int id);
        Task CreateAsync(NewsArticle news, IEnumerable<string> tags);
        Task UpdateAsync(NewsArticle news, IEnumerable<string> tags);
        Task DeleteAsync(int id);
        Task<IEnumerable<NewsArticle>> GetByAuthorAsync(int authorId);
        Task<IEnumerable<NewsArticle>> GetByDateRangeAsync(DateTime start, DateTime end);
    }
}
