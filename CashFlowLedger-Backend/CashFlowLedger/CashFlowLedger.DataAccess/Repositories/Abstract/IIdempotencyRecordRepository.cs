using CashFlowLedger.Entities.Concrete;

namespace CashFlowLedger.DataAccess.Repositories.Abstract
{
    public interface IIdempotencyRecordRepository
    {
        Task LockKeyAsync(Guid userId, string idempotencyKey);
        Task<IdempotencyRecord?> GetAsync(Guid userId, string idempotencyKey);
        Task AddAsync(IdempotencyRecord record);
    }
}
