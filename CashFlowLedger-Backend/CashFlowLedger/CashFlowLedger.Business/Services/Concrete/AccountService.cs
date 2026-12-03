using CashFlowLedger.Business.DTOs.Accounts;
using CashFlowLedger.Business.Services.Abstract;
using CashFlowLedger.DataAccess.Repositories.Abstract;

namespace CashFlowLedger.Business.Services.Concrete
{
    public class AccountService : IAccountService
    {
        private readonly IAccountRepository _accountRepository;

        public AccountService(IAccountRepository accountRepository)
        {
            _accountRepository = accountRepository;
        }

        public async Task<List<AccountResponse>> GetMyAccountsAsync(Guid userId)
        {
            var accounts = await _accountRepository.GetByUserIdAsync(userId);

            return accounts.Select(a => new AccountResponse
            {
                FullName = a.User.FullName,
                AccountNumber = a.AccountNumber,
                Currency = a.Currency,
                Balance = a.Balance,
                Status = a.Status.ToString(),
                CreatedAt = a.CreatedAt
            }).ToList();
        }
    }
}
