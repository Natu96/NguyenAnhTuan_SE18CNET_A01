using BusinessObjects.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Services
{
    public interface IAccountService
    {
        Task<SystemAccount?> AuthenticateAsync(string email, string password);
        Task<IEnumerable<SystemAccount>> GetAllAsync();
        Task<SystemAccount> GetByIdAsync(int id);
        Task AddAsync(SystemAccount acc);
        Task UpdateAsync(SystemAccount acc);
        Task DeleteAsync(int id);
    }
}
