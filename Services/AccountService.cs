using BusinessObjects.Models;
using Repositories;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Services
{
    public class AccountService : IAccountService
    {
        private readonly IAccountRepository _repo;

        // Mặc định admin account
        private const string AdminEmail = "admin@FUNewsManagementSystem.org";
        private const string AdminPassword = "@@abc123@@";

        public AccountService(IAccountRepository repo)
        {
            _repo = repo;
        }

        public async Task<SystemAccount?> AuthenticateAsync(string email, string password)
        {
            // Nếu login bằng admin mặc định
            if (email == AdminEmail && password == AdminPassword)
            {
                return new SystemAccount
                {
                    AccountName = "Admin",
                    AccountEmail = AdminEmail,
                    AccountRole = 1,
                    AccountPassword = AdminPassword
                };
            }

            // Nếu login bằng tài khoản trong database
            var acc = await _repo.GetByEmailAsync(email);
            if (acc == null) return null;
            return acc.AccountPassword == password ? acc : null;
        }

        public async Task<IEnumerable<SystemAccount>> GetAllAsync() => await _repo.GetAllAsync();
        public async Task<SystemAccount?> GetByIdAsync(int id) => await _repo.GetByIdAsync(id);
        public async Task AddAsync(SystemAccount acc) => await _repo.AddAsync(acc);
        public async Task UpdateAsync(SystemAccount acc) => await _repo.UpdateAsync(acc);
        public async Task DeleteAsync(int id) => await _repo.DeleteAsync(id);
    }
}
