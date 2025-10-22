using BusinessObjects.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DataAccessObjects
{
    public class AccountDAO
    {
        private readonly FUNewsManagement _context;

        public AccountDAO(FUNewsManagement context)
        {
            _context = context;
        }

        public async Task<SystemAccount?> CheckLoginAsync(string email, string password)
        {
            return await _context.SystemAccounts
                .FirstOrDefaultAsync(a => a.AccountEmail == email &&
                                          a.AccountPassword == password);
        }

        public async Task<List<SystemAccount>> GetAllAsync()
        {
            return await _context.SystemAccounts.AsNoTracking().ToListAsync();
        }

        public async Task<SystemAccount?> GetByIdAsync(int id)
        {
            return await _context.SystemAccounts.FindAsync(id);
        }

        public async Task AddAsync(SystemAccount acc)
        {
            await _context.SystemAccounts.AddAsync(acc);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(SystemAccount acc)
        {
            _context.SystemAccounts.Update(acc);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var a = await _context.SystemAccounts.FindAsync(id);
            if (a != null)
            {
                _context.SystemAccounts.Remove(a);
                await _context.SaveChangesAsync();
            }
        }
    }
}
