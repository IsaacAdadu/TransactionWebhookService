namespace TransactionWebhookService.Models
{
    public class TransactionSummary
    {
        public Guid Id { get; set; }

        public string TransactionId { get; set; } = default!;

        public decimal Fee { get; set; }

        public decimal NetAmount { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
