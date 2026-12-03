using System.ComponentModel.DataAnnotations;

namespace CashFlowLedger.Business.DTOs.Auth
{
    public class LoginRequest
    {
        [Required(ErrorMessage = "E-posta zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi girin.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Parola zorunludur.")]
        public string Password { get; set; } = string.Empty;
    }
}
