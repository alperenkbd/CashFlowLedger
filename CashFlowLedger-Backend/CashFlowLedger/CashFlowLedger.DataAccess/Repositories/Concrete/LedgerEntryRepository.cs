using CashFlowLedger.DataAccess.Context;
using CashFlowLedger.DataAccess.Repositories.Abstract;
using CashFlowLedger.Entities.Concrete;
using Microsoft.EntityFrameworkCore;

namespace CashFlowLedger.DataAccess.Repositories.Concrete
{
    public class LedgerEntryRepository : ILedgerEntryRepository
    {
        private readonly AppDbContext _context;

        public LedgerEntryRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(LedgerEntry ledgerEntry)
        {
            await _context.LedgerEntries.AddAsync(ledgerEntry);
        }

        public Task<List<LedgerEntry>> GetByTransactionsForAccountsAsync(IEnumerable<Guid> transactionIds, IEnumerable<Guid> accountIds)
        {
            return _context.LedgerEntries
                .AsNoTracking()
                .Where(l => transactionIds.Contains(l.TransactionId) && accountIds.Contains(l.AccountId))
                .ToListAsync();
        }
    }
}
