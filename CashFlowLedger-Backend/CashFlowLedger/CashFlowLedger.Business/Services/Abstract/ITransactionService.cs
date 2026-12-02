using CashFlowLedger.Business.DTOs.Transactions;

namespace CashFlowLedger.Business.Services.Abstract
{
    public interface ITransactionService
    {
        Task<List<TransactionResponse>> GetMyTransactionsAsync(Guid userId);
    }
}
