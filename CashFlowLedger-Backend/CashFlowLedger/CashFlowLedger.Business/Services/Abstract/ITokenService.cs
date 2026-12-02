using CashFlowLedger.Business.DTOs.Auth;
using CashFlowLedger.Entities.Concrete;

namespace CashFlowLedger.Business.Services.Abstract
{
    public interface ITokenService
    {
        AuthResponse CreateToken(User user);
    }
}
