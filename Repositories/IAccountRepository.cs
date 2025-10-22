using BusinessObjects.Models;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Repositories
{
    public interface IAccountRepository
    {
        Task<SystemAccount> GetByEmailAsync(string email);
        Task<SystemAccount> GetByIdAsync(int id);
        Task<IEnumerable<SystemAccount>> GetAllAsync();
        Task AddAsync(SystemAccount acc);
        Task UpdateAsync(SystemAccount acc);
        Task DeleteAsync(int id);
    }
}
