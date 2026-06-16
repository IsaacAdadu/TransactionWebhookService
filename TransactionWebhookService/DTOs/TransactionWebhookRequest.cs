namespace TransactionWebhookService.DTOs
{
    public class TransactionWebhookRequest
    {
        public string TransactionId { get; set; } = default!;

        public string AccountId { get; set; } = default!;

        public decimal Amount { get; set; }

        public string Currency { get; set; } = default!;

        public string TransactionType { get; set; } = default!;

        public DateTime Timestamp { get; set; }
    }
}
