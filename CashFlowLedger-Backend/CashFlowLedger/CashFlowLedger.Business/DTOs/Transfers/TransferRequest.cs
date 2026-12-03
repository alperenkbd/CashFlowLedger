using System.ComponentModel.DataAnnotations;

namespace CashFlowLedger.Business.DTOs.Transfers
{
    public class TransferRequest
    {
        [Required(ErrorMessage = "Gönderen hesap numarası zorunludur.")]
        [MaxLength(20, ErrorMessage = "Hesap numarası en fazla 20 karakter olabilir.")]
        public string SourceAccountNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Alıcı hesap numarası zorunludur.")]
        [MaxLength(20, ErrorMessage = "Hesap numarası en fazla 20 karakter olabilir.")]
        public string TargetAccountNumber { get; set; } = string.Empty;

        [Range(typeof(decimal), "0.01", "1000000000", ErrorMessage = "Tutar 0,01 ile 1.000.000.000 arasında olmalıdır.")]
        public decimal Amount { get; set; }

        [MaxLength(250, ErrorMessage = "Açıklama en fazla 250 karakter olabilir.")]
        public string? Description { get; set; }
    }
}
