using Microsoft.EntityFrameworkCore;
using TransactionWebhookService.Models;

namespace TransactionWebhookService.Data
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
        {
        }

        public DbSet<Transaction> Transactions => Set<Transaction>();

        public DbSet<TransactionSummary> TransactionSummaries => Set<TransactionSummary>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Transaction>(entity =>
            {
                entity.ToTable("transactions");

                entity.HasKey(x => x.Id);

                entity.HasIndex(x => x.TransactionId)
                      .IsUnique();

                entity.Property(x => x.TransactionId)
                      .HasMaxLength(100)
                      .IsRequired();
            });

            modelBuilder.Entity<TransactionSummary>(entity =>
            {
                entity.ToTable("transaction_summaries");

                entity.HasKey(x => x.Id);
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}
