using CashFlowLedger.Entities.Enums;

namespace CashFlowLedger.Entities.Concrete
{
    public class Transaction
    {
        public Guid Id { get; set; }
        public Guid SourceAccountId { get; set; }
        public Guid TargetAccountId { get; set; }
        public decimal Amount { get; set; }
        public TransactionStatus Status { get; set; }
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
