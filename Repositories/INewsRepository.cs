using BusinessObjects.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Repositories
{
    public interface INewsRepository
    {
        Task<IEnumerable<NewsArticle>> GetActiveAsync();
        Task<IEnumerable<NewsArticle>> SearchActiveAsync(string keyword);
        Task<NewsArticle> GetByIdAsync(int id);
        Task AddAsync(NewsArticle news);
        Task UpdateAsync(NewsArticle news);
        Task DeleteAsync(int id);
        Task<IEnumerable<NewsArticle>> GetByAuthorAsync(int authorId);
        Task<IEnumerable<NewsArticle>> GetByDateRangeAsync(DateTime start, DateTime end);
    }
}
