using System.ComponentModel.DataAnnotations;

namespace CashFlowLedger.Business.DTOs.Transfers
{
    public class TransferRequest
    {
        [Required]
        [MaxLength(20)]
        public string SourceAccountNumber { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string TargetAccountNumber { get; set; } = string.Empty;

        [Range(typeof(decimal), "0.01", "1000000000")]
        public decimal Amount { get; set; }

        [MaxLength(250)]
        public string? Description { get; set; }
    }
}
