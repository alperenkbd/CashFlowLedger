using CashFlowLedger.Business.DTOs.Transactions;
using CashFlowLedger.Business.Services.Abstract;
using CashFlowLedger.DataAccess.Repositories.Abstract;

namespace CashFlowLedger.Business.Services.Concrete
{
    public class TransactionService : ITransactionService
    {
        private readonly IAccountRepository _accountRepository;
        private readonly ITransactionRepository _transactionRepository;
        private readonly ILedgerEntryRepository _ledgerEntryRepository;

        public TransactionService(
            IAccountRepository accountRepository,
            ITransactionRepository transactionRepository,
            ILedgerEntryRepository ledgerEntryRepository)
        {
            _accountRepository = accountRepository;
            _transactionRepository = transactionRepository;
            _ledgerEntryRepository = ledgerEntryRepository;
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

            var balancesAfter = (await _ledgerEntryRepository.GetByTransactionsForAccountsAsync(
                    transactions.Select(t => t.Id), myAccountIds))
                .ToDictionary(l => l.TransactionId, l => l.BalanceAfter);

            return transactions.Select(t => new TransactionResponse
            {
                TransactionId = t.Id,
                SourceAccountNumber = accountNumbers[t.SourceAccountId],
                TargetAccountNumber = accountNumbers[t.TargetAccountId],
                Amount = t.Amount,
                BalanceAfter = balancesAfter[t.Id],
                Description = t.Description,
                Status = t.Status.ToString(),
                Direction = myAccountIds.Contains(t.SourceAccountId) ? "Outgoing" : "Incoming",
                CreatedAt = t.CreatedAt
            }).ToList();
        }
    }
}
