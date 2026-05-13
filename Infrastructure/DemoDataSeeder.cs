using DabManager.SingleRun.Modules.Accounts.Domain;
using DabManager.SingleRun.Modules.Audit.Domain;
using DabManager.SingleRun.Modules.Banks.Domain;
using DabManager.SingleRun.Modules.Dabs.Domain;
using DabManager.SingleRun.Modules.Identity.Domain;
using DabManager.SingleRun.Modules.Transactions.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DabManager.SingleRun.Infrastructure;

public static class DemoDataSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        var db = services.GetRequiredService<DabManagerDbContext>();
        var userManager = services.GetRequiredService<UserManager<AppUser>>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

        await SeedRolesAsync(roleManager);
        await SeedAccountsAsync(userManager);
        await SeedBusinessDataAsync(db);
    }

    private static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
    {
        foreach (var role in new[] { AppRoles.Admin, AppRoles.User })
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }
    }

    private static async Task SeedAccountsAsync(UserManager<AppUser> userManager)
    {
        await CreateUserIfMissingAsync(userManager, "admin", "admin@dab.local", "Admin DAB", "Admin123!", AppRoles.Admin);
        await CreateUserIfMissingAsync(userManager, "user", "user@dab.local", "Simple User", "User123!", AppRoles.User);
    }

    private static async Task CreateUserIfMissingAsync(UserManager<AppUser> userManager, string login, string email, string fullName, string password, string role)
    {
        var user = await userManager.FindByNameAsync(login);
        if (user is null)
        {
            user = new AppUser
            {
                UserName = login,
                Email = email,
                FullName = fullName,
                EmailConfirmed = true
            };

            var created = await userManager.CreateAsync(user, password);
            if (!created.Succeeded)
            {
                var errors = string.Join(", ", created.Errors.Select(x => x.Description));
                throw new InvalidOperationException($"Cannot seed user {login}: {errors}");
            }
        }

        if (!await userManager.IsInRoleAsync(user, role))
        {
            await userManager.AddToRoleAsync(user, role);
        }
    }

    private static async Task SeedBusinessDataAsync(DabManagerDbContext db)
    {
        if (await db.Banks.AnyAsync())
        {
            return;
        }

        var bank = new Bank
        {
            Code = "DAB-001",
            Name = "Banque Centrale Digital Desk",
            Email = "contact@bcd.tn",
            Street = "Avenue Habib Bourguiba",
            City = "Tunis"
        };

        var dabs = new[]
        {
            new DabTerminal { Code = "DAB-TUN-01", Location = "Tunis Centre", Status = "Online", CashLevel = 78 },
            new DabTerminal { Code = "DAB-SFX-02", Location = "Sfax Medina", Status = "Maintenance", CashLevel = 31 },
            new DabTerminal { Code = "DAB-SUS-03", Location = "Sousse Corniche", Status = "Online", CashLevel = 92 }
        };

        var account1 = new BankAccount
        {
            Number = "221-457-990",
            Owner = "Yassine Mansouri",
            Type = "Courant",
            Balance = 2350.750m,
            Bank = bank
        };

        var account2 = new BankAccount
        {
            Number = "221-458-118",
            Owner = "Nour Ben Salem",
            Type = "Epargne",
            Balance = 8640.000m,
            Bank = bank
        };

        account1.Cards.Add(new BankCard { Number = "4759-0021", ExpiresAt = DateTime.UtcNow.AddYears(3), Active = true });
        account2.Cards.Add(new BankCard { Number = "4759-0088", ExpiresAt = DateTime.UtcNow.AddYears(2), Active = true });

        var tx1 = new BankingTransaction
        {
            Account = account1,
            Dab = dabs[0],
            Type = "Retrait",
            Label = "Retrait DAB Tunis Centre",
            Amount = 120.000m,
            CreatedAt = DateTime.UtcNow.AddHours(-5)
        };

        var tx2 = new BankingTransaction
        {
            Account = account2,
            Dab = dabs[2],
            Type = "Transfert",
            Label = "Transfert vers 221-457-990",
            Amount = 300.000m,
            DestinationAccountNumber = account1.Number,
            CreatedAt = DateTime.UtcNow.AddHours(-2)
        };

        db.Banks.Add(bank);
        db.Dabs.AddRange(dabs);
        db.Accounts.AddRange(account1, account2);
        db.Transactions.AddRange(tx1, tx2);
        db.AuditLogs.AddRange(
            new AuditLog { ServiceName = "IdentityService", Action = "Seed roles Admin/User and demo logins", Level = "Info" },
            new AuditLog { ServiceName = "BankService", Action = "Seed bank profile", Level = "Info" },
            new AuditLog { ServiceName = "TransactionService", Action = "Seed sample banking transactions", Level = "Info" }
        );

        await db.SaveChangesAsync();
    }
}
