using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using TransactionWebhookService.Data;
using TransactionWebhookService.DTOs;
using TransactionWebhookService.Services;
using Xunit;

namespace TransactionWebhookService.Tests
{
    public class TransactionServiceTests
    {
        private AppDbContext GetDbContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new AppDbContext(options);
        }

        [Fact]
        public async Task Should_Process_Transaction_And_Create_Summary()
        {
            // Arrange
            var db = GetDbContext();
            var service = new TransactionService(db);

            var request = new TransactionWebhookRequest
            {
                TransactionId = "TXN001",
                AccountId = "ACC001",
                Amount = 1000,
                Currency = "NGN",
                TransactionType = "CREDIT",
                Timestamp = DateTime.UtcNow
            };

            // Act
            var result = await service.ProcessAsync(request, CancellationToken.None);

            // Assert
            result.IsDuplicate.Should().BeFalse();

            db.Transactions.Should().HaveCount(1);
            db.TransactionSummaries.Should().HaveCount(1);

            var summary = db.TransactionSummaries.First();

            summary.Fee.Should().Be(10);
            summary.NetAmount.Should().Be(990);
        }

        [Fact]
        public async Task Should_Not_Process_Duplicate_Transaction()
        {
            // Arrange
            var db = GetDbContext();
            var service = new TransactionService(db);

            var request = new TransactionWebhookRequest
            {
                TransactionId = "TXN001",
                AccountId = "ACC001",
                Amount = 1000,
                Currency = "NGN",
                TransactionType = "CREDIT",
                Timestamp = DateTime.UtcNow
            };

            // Act - first call
            await service.ProcessAsync(request, CancellationToken.None);

            // Act - duplicate call
            var result = await service.ProcessAsync(request, CancellationToken.None);

            // Assert
            result.IsDuplicate.Should().BeTrue();

            db.Transactions.Should().HaveCount(1);
            db.TransactionSummaries.Should().HaveCount(1);
        }
    }
}
