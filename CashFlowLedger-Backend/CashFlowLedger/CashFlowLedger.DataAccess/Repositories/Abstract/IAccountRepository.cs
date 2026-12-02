using CashFlowLedger.Entities.Concrete;

namespace CashFlowLedger.DataAccess.Repositories.Abstract
{
    public interface IAccountRepository
    {
        Task<bool> ExistsByAccountNumberAsync(string accountNumber);
        Task AddAsync(Account account);
        Task<List<Account>> GetByUserIdAsync(Guid userId);
        Task<List<Account>> GetByIdsAsync(IEnumerable<Guid> ids);
        Task<List<Account>> GetByAccountNumbersForUpdateAsync(string firstAccountNumber, string secondAccountNumber);
    }
}
