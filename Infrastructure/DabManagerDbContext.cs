using DabManager.SingleRun.Modules.Accounts.Domain;
using DabManager.SingleRun.Modules.Audit.Domain;
using DabManager.SingleRun.Modules.Banks.Domain;
using DabManager.SingleRun.Modules.Dabs.Domain;
using DabManager.SingleRun.Modules.Identity.Domain;
using DabManager.SingleRun.Modules.Transactions.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DabManager.SingleRun.Infrastructure;

public class DabManagerDbContext : IdentityDbContext<AppUser>
{
    public DabManagerDbContext(DbContextOptions<DabManagerDbContext> options) : base(options) { }

    public DbSet<Bank> Banks => Set<Bank>();
    public DbSet<BankAccount> Accounts => Set<BankAccount>();
    public DbSet<BankCard> Cards => Set<BankCard>();
    public DbSet<DabTerminal> Dabs => Set<DabTerminal>();
    public DbSet<BankingTransaction> Transactions => Set<BankingTransaction>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Identity table names are aligned with the assignment wording: Compte(login, password, role).
        modelBuilder.Entity<AppUser>().ToTable("Compte");
        modelBuilder.Entity<IdentityRole>().ToTable("Role");
        modelBuilder.Entity<IdentityUserRole<string>>().ToTable("CompteRole");
        modelBuilder.Entity<IdentityUserClaim<string>>().ToTable("CompteClaim");
        modelBuilder.Entity<IdentityUserLogin<string>>().ToTable("CompteLogin");
        modelBuilder.Entity<IdentityRoleClaim<string>>().ToTable("RoleClaim");
        modelBuilder.Entity<IdentityUserToken<string>>().ToTable("CompteToken");

        modelBuilder.Entity<AppUser>()
            .Property(x => x.FullName)
            .HasMaxLength(80)
            .IsRequired();

        modelBuilder.Entity<Bank>().HasIndex(x => x.Code).IsUnique();
        modelBuilder.Entity<BankAccount>().HasIndex(x => x.Number).IsUnique();
        modelBuilder.Entity<BankCard>().HasIndex(x => x.Number).IsUnique();
        modelBuilder.Entity<DabTerminal>().HasIndex(x => x.Code).IsUnique();

        modelBuilder.Entity<Bank>()
            .HasMany(x => x.Accounts)
            .WithOne(x => x.Bank)
            .HasForeignKey(x => x.BankId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<BankAccount>()
            .HasMany(x => x.Cards)
            .WithOne(x => x.Account)
            .HasForeignKey(x => x.AccountId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<BankingTransaction>()
            .HasOne(x => x.Account)
            .WithMany(x => x.Transactions)
            .HasForeignKey(x => x.AccountId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<BankingTransaction>()
            .HasOne(x => x.Dab)
            .WithMany(x => x.Transactions)
            .HasForeignKey(x => x.DabId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<BankAccount>().Property(x => x.Balance).HasPrecision(18, 3);
        modelBuilder.Entity<BankingTransaction>().Property(x => x.Amount).HasPrecision(18, 3);
    }
}
