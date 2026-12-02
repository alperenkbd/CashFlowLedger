namespace CashFlowLedger.Entities.Concrete
{
    public class IdempotencyRecord
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string IdempotencyKey { get; set; } = string.Empty;
        public string RequestHash { get; set; } = string.Empty;
        public Guid? TransactionId { get; set; }
        public int ResponseStatus { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
