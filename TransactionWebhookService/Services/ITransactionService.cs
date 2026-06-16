using TransactionWebhookService.DTOs;

namespace TransactionWebhookService.Services
{
    public interface ITransactionService
    {
        Task<ProcessTransactionResult> ProcessAsync( TransactionWebhookRequest request,
        CancellationToken cancellationToken);
        // public record ProcessTransactionResult(bool IsDuplicate, string Message);
    }

}
