using CashFlowLedger.Entities.Concrete;

namespace CashFlowLedger.DataAccess.Repositories.Abstract
{
    public interface IAccountRepository
    {
        Task<bool> ExistsByAccountNumberAsync(string accountNumber);
        Task AddAsync(Account account);
    }
}
