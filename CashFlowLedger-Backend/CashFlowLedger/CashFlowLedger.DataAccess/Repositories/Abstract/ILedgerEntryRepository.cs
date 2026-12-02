using CashFlowLedger.Entities.Concrete;

namespace CashFlowLedger.DataAccess.Repositories.Abstract
{
    public interface ILedgerEntryRepository
    {
        Task AddAsync(LedgerEntry ledgerEntry);
    }
}
