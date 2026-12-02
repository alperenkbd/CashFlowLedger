using CashFlowLedger.Business.DTOs.Accounts;

namespace CashFlowLedger.Business.Services.Abstract
{
    public interface IAccountService
    {
        Task<List<AccountResponse>> GetMyAccountsAsync(Guid userId);
    }
}
