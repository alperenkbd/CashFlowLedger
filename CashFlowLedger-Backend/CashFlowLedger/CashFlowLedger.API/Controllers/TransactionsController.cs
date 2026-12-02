using CashFlowLedger.API.Extensions;
using CashFlowLedger.Business.Services.Abstract;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CashFlowLedger.API.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/transactions")]
    public class TransactionsController : ControllerBase
    {
        private readonly ITransactionService _transactionService;

        public TransactionsController(ITransactionService transactionService)
        {
            _transactionService = transactionService;
        }

        [HttpGet]
        public async Task<IActionResult> GetMyTransactions()
        {
            var transactions = await _transactionService.GetMyTransactionsAsync(User.GetUserId());
            return Ok(transactions);
        }
    }
}
