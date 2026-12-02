using CashFlowLedger.Entities.Concrete;

namespace CashFlowLedger.DataAccess.Repositories.Abstract
{
    public interface ITransactionRepository
    {
        Task AddAsync(Transaction transaction);
        Task<Transaction?> GetByIdAsync(Guid id);
        Task<List<Transaction>> GetByAccountIdsAsync(IEnumerable<Guid> accountIds);
    }
}
