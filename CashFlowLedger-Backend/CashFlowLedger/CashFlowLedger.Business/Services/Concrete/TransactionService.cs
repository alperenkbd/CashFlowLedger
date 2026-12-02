using CashFlowLedger.Business.DTOs.Transactions;
using CashFlowLedger.Business.Services.Abstract;
using CashFlowLedger.DataAccess.Repositories.Abstract;

namespace CashFlowLedger.Business.Services.Concrete
{
    public class TransactionService : ITransactionService
    {
        private readonly IAccountRepository _accountRepository;
        private readonly ITransactionRepository _transactionRepository;

        public TransactionService(IAccountRepository accountRepository, ITransactionRepository transactionRepository)
        {
            _accountRepository = accountRepository;
            _transactionRepository = transactionRepository;
        }

        public async Task<List<TransactionResponse>> GetMyTransactionsAsync(Guid userId)
        {
            var myAccounts = await _accountRepository.GetByUserIdAsync(userId);
            var myAccountIds = myAccounts.Select(a => a.Id).ToHashSet();

            var transactions = await _transactionRepository.GetByAccountIdsAsync(myAccountIds);

            var relatedAccountIds = transactions
                .SelectMany(t => new[] { t.SourceAccountId, t.TargetAccountId })
                .Distinct();

            var accountNumbers = (await _accountRepository.GetByIdsAsync(relatedAccountIds))
                .ToDictionary(a => a.Id, a => a.AccountNumber);

            return transactions.Select(t => new TransactionResponse
            {
                TransactionId = t.Id,
                SourceAccountNumber = accountNumbers[t.SourceAccountId],
                TargetAccountNumber = accountNumbers[t.TargetAccountId],
                Amount = t.Amount,
                Description = t.Description,
                Status = t.Status.ToString(),
                Direction = myAccountIds.Contains(t.SourceAccountId) ? "Outgoing" : "Incoming",
                CreatedAt = t.CreatedAt
            }).ToList();
        }
    }
}
