using CashFlowLedger.DataAccess.Context;
using CashFlowLedger.DataAccess.Repositories.Abstract;
using CashFlowLedger.Entities.Concrete;
using Microsoft.EntityFrameworkCore;

namespace CashFlowLedger.DataAccess.Repositories.Concrete
{
    public class IdempotencyRecordRepository : IIdempotencyRecordRepository
    {
        private readonly AppDbContext _context;

        public IdempotencyRecordRepository(AppDbContext context)
        {
            _context = context;
        }

        // Transaction-scoped advisory lock: concurrent requests with the same user + key wait here
        // until the first one commits or rolls back. Must be called inside an open database transaction.
        public async Task LockKeyAsync(Guid userId, string idempotencyKey)
        {
            var lockKey = $"{userId}:{idempotencyKey}";

            await _context.Database.ExecuteSqlInterpolatedAsync(
                $"SELECT pg_advisory_xact_lock(hashtextextended({lockKey}, 0))");
        }

        public Task<IdempotencyRecord?> GetAsync(Guid userId, string idempotencyKey)
        {
            return _context.IdempotencyRecords
                .AsNoTracking()
                .FirstOrDefaultAsync(i => i.UserId == userId && i.IdempotencyKey == idempotencyKey);
        }

        public async Task AddAsync(IdempotencyRecord record)
        {
            await _context.IdempotencyRecords.AddAsync(record);
        }
    }
}
