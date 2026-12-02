using CashFlowLedger.Business.DTOs.Auth;

namespace CashFlowLedger.Business.Services.Abstract
{
    public interface IAuthService
    {
        Task<AuthResponse?> RegisterAsync(RegisterRequest request);
        Task<AuthResponse?> LoginAsync(LoginRequest request);
    }
}
