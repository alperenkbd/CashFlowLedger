using CashFlowLedger.Entities.Concrete;

namespace CashFlowLedger.DataAccess.Repositories.Abstract
{
    public interface ILedgerEntryRepository
    {
        Task AddAsync(LedgerEntry ledgerEntry);
        Task<List<LedgerEntry>> GetByTransactionsForAccountsAsync(IEnumerable<Guid> transactionIds, IEnumerable<Guid> accountIds);
    }
}
