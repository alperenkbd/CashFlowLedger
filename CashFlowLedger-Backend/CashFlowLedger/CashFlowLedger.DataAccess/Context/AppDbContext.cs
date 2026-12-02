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
                entity.HasOne<User>().WithMany().HasForeignKey(a => a.UserId);
            });
        }
    }
}
