using Microsoft.EntityFrameworkCore;
using WalletLedger.Core.Entities;

namespace WalletLedger.Infrastructure.Data;
public class WalletLedgerDbContext : DbContext
{
    public WalletLedgerDbContext(
        DbContextOptions<WalletLedgerDbContext> options)
        : base(options)
    {
    }
    public DbSet<User> Users { get; set; }
    public DbSet<Wallet> Wallets { get; set; }
    public DbSet<Transaction> Transactions { get; set; }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(u => u.Id);
            entity.Property(u => u.Username)
                .IsRequired()
                .HasMaxLength(50);
            entity.HasIndex(u => u.Username)
                .IsUnique();
            entity.Property(u => u.Email)
                .IsRequired()
                .HasMaxLength(255);
            entity.HasIndex(u => u.Email)
                .IsUnique();
            entity.Property(u => u.PasswordHash)
                .IsRequired();
            entity.Property(u => u.CreatedAt)
                .IsRequired();
        });

        modelBuilder.Entity<Wallet>(entity =>
        {
            entity.HasKey(w => w.Id);
            entity.Property(w => w.Balance)
                .HasPrecision(18, 2);
            entity.Property(w => w.Currency)
                .IsRequired()
                .HasMaxLength(3);
            entity.HasOne(w => w.User)
                .WithMany(u => u.Wallets)
                .HasForeignKey(w => w.UserId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.ToTable(t => t.HasCheckConstraint(
                "CK_Wallets_Balance_NonNegative",
                "\"Balance\" >= 0"));
        });

        modelBuilder.Entity<Transaction>(entity =>
        {
            entity.HasKey(t => t.Id);
            entity.Property(t => t.Amount)
                .HasPrecision(18, 2);
            entity.Property(t => t.Type)
                .IsRequired()
                .HasMaxLength(20);

            entity.HasOne(t => t.FromWallet)
                .WithMany(w => w.SentTransactions)
                .HasForeignKey(t => t.FromWalletId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(t => t.ToWallet)
                .WithMany(w => w.ReceivedTransactions)
                .HasForeignKey(t => t.ToWalletId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.ToTable(t => t.HasCheckConstraint(
                "CK_Transactions_Amount_Positive",
                "\"Amount\" > 0"));
        });
    }
}