using Microsoft.EntityFrameworkCore;
using Npgsql;
using TransactionWebhookService.Data;
using TransactionWebhookService.DTOs;
using TransactionWebhookService.Models;

namespace TransactionWebhookService.Services
{
    public class TransactionService : ITransactionService
    {
        private readonly AppDbContext _db;

        public TransactionService(AppDbContext db)
        {
            _db = db;
        }
        public async Task<ProcessTransactionResult> ProcessAsync(TransactionWebhookRequest request, CancellationToken cancellationToken)
        {
            var exists = await _db.Transactions
             .AnyAsync(
                 x => x.TransactionId == request.TransactionId,
                 cancellationToken);

            if (exists)
            {
                return new ProcessTransactionResult(
                    true,
                    "Transaction already processed");
            }

            var transaction = new Transaction
            {
                Id = Guid.NewGuid(),
                TransactionId = request.TransactionId,
                AccountId = request.AccountId,
                Amount = request.Amount,
                Currency = request.Currency,
                TransactionType = request.TransactionType,
                Timestamp = request.Timestamp
            };

            _db.Transactions.Add(transaction);

            
            var fee = CalculateFee(request.Amount);

            var summary = new TransactionSummary
            {
                Id = Guid.NewGuid(),
                TransactionId = request.TransactionId,
                Fee = fee,
                NetAmount = request.Amount - fee
            };

            _db.TransactionSummaries.Add(summary);

            try
            {
                await _db.SaveChangesAsync(cancellationToken);

                return new ProcessTransactionResult(
                    false,
                    "Transaction processed successfully");
            }
            catch (DbUpdateException ex)
                when (ex.InnerException is PostgresException postgres &&
                       postgres.SqlState == PostgresErrorCodes.UniqueViolation)
            {
                return new ProcessTransactionResult(
                    true,
                    "Transaction already processed");
            }
        }

        private decimal CalculateFee(decimal amount)
        {
            const decimal rate = 0.01m;
            return amount * rate;
        }
    }
    
}
