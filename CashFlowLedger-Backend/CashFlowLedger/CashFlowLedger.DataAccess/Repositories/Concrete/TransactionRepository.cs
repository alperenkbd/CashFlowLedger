using CashFlowLedger.DataAccess.Context;
using CashFlowLedger.DataAccess.Repositories.Abstract;
using CashFlowLedger.Entities.Concrete;
using Microsoft.EntityFrameworkCore;

namespace CashFlowLedger.DataAccess.Repositories.Concrete
{
    public class TransactionRepository : ITransactionRepository
    {
        private readonly AppDbContext _context;

        public TransactionRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Transaction transaction)
        {
            await _context.Transactions.AddAsync(transaction);
        }

        public Task<Transaction?> GetByIdAsync(Guid id)
        {
            return _context.Transactions.AsNoTracking().FirstOrDefaultAsync(t => t.Id == id);
        }

        public Task<List<Transaction>> GetByAccountIdsAsync(IEnumerable<Guid> accountIds)
        {
            return _context.Transactions
                .AsNoTracking()
                .Where(t => accountIds.Contains(t.SourceAccountId) || accountIds.Contains(t.TargetAccountId))
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();
        }
    }
}
