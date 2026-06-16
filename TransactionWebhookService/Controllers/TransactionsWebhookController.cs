using Microsoft.AspNetCore.Mvc;
using TransactionWebhookService.DTOs;
using TransactionWebhookService.Services;

namespace TransactionWebhookService.Controllers
{
    [ApiController]
    [Route("webhooks/transactions")]
    public class TransactionsWebhookController: ControllerBase
    {
        private readonly ITransactionService _service;

        public TransactionsWebhookController(
            ITransactionService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Receive(TransactionWebhookRequest request,
            CancellationToken cancellationToken)
        {
            var result = await _service.ProcessAsync(request, cancellationToken);

            if (result.IsDuplicate)
            {
                return Ok(new
                {
                    message = result.Message
                });
            }

            return Created(string.Empty, new
            {
                message = result.Message
            });
        }
    }
}
