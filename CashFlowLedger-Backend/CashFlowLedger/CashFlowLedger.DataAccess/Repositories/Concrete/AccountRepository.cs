using CashFlowLedger.DataAccess.Context;
using CashFlowLedger.DataAccess.Repositories.Abstract;
using CashFlowLedger.Entities.Concrete;
using Microsoft.EntityFrameworkCore;

namespace CashFlowLedger.DataAccess.Repositories.Concrete
{
    public class AccountRepository : IAccountRepository
    {
        private readonly AppDbContext _context;

        public AccountRepository(AppDbContext context)
        {
            _context = context;
        }

        public Task<bool> ExistsByAccountNumberAsync(string accountNumber)
        {
            return _context.Accounts.AnyAsync(a => a.AccountNumber == accountNumber);
        }

        public async Task AddAsync(Account account)
        {
            await _context.Accounts.AddAsync(account);
        }

        public Task<List<Account>> GetByUserIdAsync(Guid userId)
        {
            return _context.Accounts
                .AsNoTracking()
                .Include(a => a.User)
                .Where(a => a.UserId == userId)
                .OrderBy(a => a.CreatedAt)
                .ToListAsync();
        }

        public Task<List<Account>> GetByIdsAsync(IEnumerable<Guid> ids)
        {
            return _context.Accounts
                .AsNoTracking()
                .Where(a => ids.Contains(a.Id))
                .ToListAsync();
        }

        // Rows are locked in Id order so that two opposite transfers (A->B and B->A) cannot deadlock.
        // Must be called inside an open database transaction; locks are held until commit/rollback.
        public Task<List<Account>> GetByAccountNumbersForUpdateAsync(string firstAccountNumber, string secondAccountNumber)
        {
            return _context.Accounts
                .FromSqlInterpolated($@"
                    SELECT * FROM ""Accounts""
                    WHERE ""AccountNumber"" = {firstAccountNumber} OR ""AccountNumber"" = {secondAccountNumber}
                    ORDER BY ""Id""
                    FOR UPDATE")
                .ToListAsync();
        }
    }
}
