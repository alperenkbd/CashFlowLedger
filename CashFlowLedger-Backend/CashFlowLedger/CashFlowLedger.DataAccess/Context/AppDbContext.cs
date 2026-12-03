using CashFlowLedger.Entities.Concrete;
using Microsoft.EntityFrameworkCore;

namespace CashFlowLedger.DataAccess.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users => Set<User>();
        public DbSet<Account> Accounts => Set<Account>();
        public DbSet<Transaction> Transactions => Set<Transaction>();
        public DbSet<LedgerEntry> LedgerEntries => Set<LedgerEntry>();
        public DbSet<IdempotencyRecord> IdempotencyRecords => Set<IdempotencyRecord>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasIndex(u => u.Email).IsUnique();
                entity.Property(u => u.Email).HasMaxLength(256);
                entity.Property(u => u.FullName).HasMaxLength(100);
            });

            modelBuilder.Entity<Account>(entity =>
            {
                entity.HasIndex(a => a.AccountNumber).IsUnique();
                entity.Property(a => a.AccountNumber).HasMaxLength(20);
                entity.Property(a => a.Currency).HasMaxLength(3);
                entity.Property(a => a.Balance).HasPrecision(18, 2);
                entity.ToTable(t => t.HasCheckConstraint("CK_Accounts_Balance", "\"Balance\" >= 0"));
                entity.HasOne(a => a.User).WithMany().HasForeignKey(a => a.UserId);
            });

            modelBuilder.Entity<Transaction>(entity =>
            {
                entity.Property(t => t.Amount).HasPrecision(18, 2);
                entity.Property(t => t.Description).HasMaxLength(250);
                entity.ToTable(t =>
                {
                    t.HasCheckConstraint("CK_Transactions_Amount", "\"Amount\" > 0");
                    t.HasCheckConstraint("CK_Transactions_Accounts", "\"SourceAccountId\" <> \"TargetAccountId\"");
                });
                entity.HasOne<Account>().WithMany().HasForeignKey(t => t.SourceAccountId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne<Account>().WithMany().HasForeignKey(t => t.TargetAccountId).OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<LedgerEntry>(entity =>
            {
                entity.Property(l => l.Amount).HasPrecision(18, 2);
                entity.Property(l => l.BalanceAfter).HasPrecision(18, 2);
                entity.ToTable(t => t.HasCheckConstraint("CK_LedgerEntries_Amount", "\"Amount\" <> 0"));
                entity.HasOne<Transaction>().WithMany().HasForeignKey(l => l.TransactionId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne<Account>().WithMany().HasForeignKey(l => l.AccountId).OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<IdempotencyRecord>(entity =>
            {
                entity.HasIndex(i => new { i.UserId, i.IdempotencyKey }).IsUnique();
                entity.Property(i => i.IdempotencyKey).HasMaxLength(100);
                entity.Property(i => i.RequestHash).HasMaxLength(128);
                entity.HasOne<User>().WithMany().HasForeignKey(i => i.UserId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne<Transaction>().WithMany().HasForeignKey(i => i.TransactionId).OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
