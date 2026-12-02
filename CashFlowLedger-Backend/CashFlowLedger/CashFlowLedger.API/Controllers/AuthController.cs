using CashFlowLedger.Business.DTOs.Auth;
using CashFlowLedger.Business.Services.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace CashFlowLedger.API.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequest request)
        {
            var response = await _authService.RegisterAsync(request);

            if (response == null)
            {
                return Conflict(new { message = "Bu e-posta adresi zaten kayıtlı." });
            }

            return Ok(response);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            var response = await _authService.LoginAsync(request);

            if (response == null)
            {
                return Unauthorized(new { message = "E-posta veya parola hatalı." });
            }

            return Ok(response);
        }
    }
}
