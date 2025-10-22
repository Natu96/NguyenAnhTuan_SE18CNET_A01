using BusinessObjects.Models;
using DataAccessObjects;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Repositories
{
    public class AccountRepository : IAccountRepository
    {
        private readonly FUNewsManagement _db;

        public AccountRepository(FUNewsManagement db)
        {
            _db = db;
        }

        public async Task AddAsync(SystemAccount acc)
        {
            await _db.SystemAccounts.AddAsync(acc);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var account = await _db.SystemAccounts.FindAsync(id);
            if (account == null)
                throw new KeyNotFoundException($"Account with id {id} not found.");

            _db.SystemAccounts.Remove(account);
            await _db.SaveChangesAsync();
        }

        public async Task<IEnumerable<SystemAccount>> GetAllAsync()
        {
            return await _db.SystemAccounts.AsNoTracking().ToListAsync();
        }

        public async Task<SystemAccount?> GetByEmailAsync(string email)
        {
            return await _db.SystemAccounts.FirstOrDefaultAsync(a => a.AccountEmail == email);
        }


        public async Task<SystemAccount> GetByIdAsync(int id)
        {
            var account = await _db.SystemAccounts.FindAsync(id);
            if (account == null)
                throw new KeyNotFoundException($"Account with id {id} not found.");
            return account;
        }

        public async Task UpdateAsync(SystemAccount acc)
        {
            _db.SystemAccounts.Update(acc);
            await _db.SaveChangesAsync();
        }
    }
}
