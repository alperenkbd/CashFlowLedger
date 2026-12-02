using CashFlowLedger.API.Extensions;
using CashFlowLedger.Business.DTOs.Transfers;
using CashFlowLedger.Business.Services.Abstract;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CashFlowLedger.API.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/transfers")]
    public class TransfersController : ControllerBase
    {
        private readonly ITransferService _transferService;

        public TransfersController(ITransferService transferService)
        {
            _transferService = transferService;
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey,
            TransferRequest request)
        {
            var response = await _transferService.CreateTransferAsync(User.GetUserId(), idempotencyKey ?? string.Empty, request);
            return StatusCode(StatusCodes.Status201Created, response);
        }
    }
}
