using CashFlowLedger.DataAccess.Context;
using CashFlowLedger.DataAccess.Repositories.Abstract;
using CashFlowLedger.Entities.Concrete;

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
    }
}
