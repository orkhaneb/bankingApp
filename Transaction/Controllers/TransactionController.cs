using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading;
using System.Threading.Tasks;
using Transaction.Models.DTOs;
using Transaction.Services;

namespace Transaction.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/transactions")]
    public class TransactionsController : ControllerBase
    {
        private readonly ITransactionService _service;
        public TransactionsController(ITransactionService service) => _service = service;

        [HttpPost("topup")]
        public async Task<IActionResult> TopUp([FromBody] TopUpDto dto, CancellationToken ct)
        {
            var result = await _service.TopUpAsync(dto, ct);
            return StatusCode(result.ErrorCode ?? 200, result);
        }

        [HttpPost("purchase")]
        public async Task<IActionResult> Purchase([FromBody] PurchaseDto dto, CancellationToken ct)
        {
            var result = await _service.PurchaseAsync(dto, ct);
            return StatusCode(result.ErrorCode ?? 200, result);
        }

        [HttpPost("refund")]
        public async Task<IActionResult> Refund([FromBody] RefundDto dto, CancellationToken ct)
        {
            var result = await _service.RefundAsync(dto, ct);
            return StatusCode(result.ErrorCode ?? 200, result);
        }

        [HttpGet("me")]
        public async Task<IActionResult> GetMine(CancellationToken ct)
        {
            var result = await _service.GetMyTransactionsAsync(ct);
            return StatusCode(result.ErrorCode ?? 200, result);
        }
    }
}
