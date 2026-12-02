using CashFlowLedger.Business.DTOs.Transactions;
using CashFlowLedger.Business.DTOs.Transfers;

namespace CashFlowLedger.Business.Services.Abstract
{
    public interface ITransferService
    {
        Task<TransactionResponse> CreateTransferAsync(Guid userId, string idempotencyKey, TransferRequest request);
    }
}
