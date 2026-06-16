namespace TransactionWebhookService.Models
{
    public class Transaction
    {
        public Guid Id { get; set; }

        public string TransactionId { get; set; } = default!;

        public string AccountId { get; set; } = default!;

        public decimal Amount { get; set; }

        public string Currency { get; set; } = default!;

        public string TransactionType { get; set; } = default!;

        public DateTime Timestamp { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
