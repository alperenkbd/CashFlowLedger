using CashFlowLedger.Entities.Concrete;

namespace CashFlowLedger.DataAccess.Repositories.Abstract
{
    public interface IUserRepository
    {
        Task<User?> GetByEmailAsync(string email);
        Task<bool> ExistsByEmailAsync(string email);
        Task AddAsync(User user);
    }
}
