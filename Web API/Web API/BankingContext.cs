using Microsoft.EntityFrameworkCore;
using Web_API.Models;

namespace Web_API
{
    public class BankingContext(DbContextOptions<BankingContext> options) : DbContext(options)
    {
        public DbSet<User>        Users         { get; set; } = null!;
        public DbSet<Account>     Accounts      { get; set; } = null!;
        public DbSet<Transaction> Transactions  { get; set; } = null!;
        public DbSet<LedgerEntry> LedgerEntries { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ---- Account (Optimistic Concurrency) ----
            modelBuilder.Entity<Account>(entity =>
            {
                entity.ToTable("Accounts");
                entity.HasKey(a => a.Id);
                entity.HasIndex(a => a.AccountNumber).IsUnique();
                entity.Property(a => a.AccountNumber).IsRequired().HasMaxLength(20);
                entity.Property(a => a.Balance).IsRequired().HasPrecision(18, 2);
                entity.Property(a => a.RowVersion).IsRowVersion(); // Concurrency token
            });

            // ---- Transaction ----
            modelBuilder.Entity<Transaction>(entity =>
            {
                entity.ToTable("Transactions");
                entity.HasKey(t => t.Id);
                entity.Property(t => t.SenderAccountNumber).IsRequired().HasMaxLength(20);
                entity.Property(t => t.ReceiverAccountNumber).IsRequired().HasMaxLength(20);
                entity.Property(t => t.Amount).IsRequired().HasPrecision(18, 2);
                entity.Property(t => t.Timestamp).HasDefaultValueSql("GETUTCDATE()");
                entity.Property(t => t.Status).HasConversion<string>().HasMaxLength(20);
                entity.Property(t => t.IdempotencyKey).HasMaxLength(100);
                entity.HasIndex(t => t.SenderAccountNumber);
                entity.HasIndex(t => t.ReceiverAccountNumber);
                entity.HasIndex(t => t.IdempotencyKey)
                      .IsUnique()
                      .HasFilter("[IdempotencyKey] IS NOT NULL");
            });

            // ---- LedgerEntry (Sổ cái bút toán kép) ----
            modelBuilder.Entity<LedgerEntry>(entity =>
            {
                entity.ToTable("LedgerEntries");
                entity.HasKey(l => l.Id);
                entity.Property(l => l.AccountNumber).IsRequired().HasMaxLength(20);
                entity.Property(l => l.EntryType).IsRequired().HasMaxLength(10);
                entity.Property(l => l.Amount).IsRequired().HasPrecision(18, 2);
                entity.Property(l => l.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
                entity.HasIndex(l => l.TransactionId);
                entity.HasIndex(l => l.AccountNumber);
                entity.HasOne(l => l.Transaction)
                      .WithMany(t => t.LedgerEntries)
                      .HasForeignKey(l => l.TransactionId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
