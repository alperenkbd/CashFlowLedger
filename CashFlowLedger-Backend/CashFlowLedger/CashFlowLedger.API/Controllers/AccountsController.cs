using CashFlowLedger.API.Extensions;
using CashFlowLedger.Business.Services.Abstract;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CashFlowLedger.API.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/accounts")]
    public class AccountsController : ControllerBase
    {
        private readonly IAccountService _accountService;

        public AccountsController(IAccountService accountService)
        {
            _accountService = accountService;
        }

        [HttpGet("me")]
        public async Task<IActionResult> GetMyAccounts()
        {
            var accounts = await _accountService.GetMyAccountsAsync(User.GetUserId());
            return Ok(accounts);
        }
    }
}
