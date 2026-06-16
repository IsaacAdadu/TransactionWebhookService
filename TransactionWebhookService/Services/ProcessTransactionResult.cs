namespace TransactionWebhookService.Services
{
    public record ProcessTransactionResult(bool IsDuplicate, string Message);
  
}
