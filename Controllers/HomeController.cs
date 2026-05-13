using DabManager.SingleRun.Infrastructure;
using DabManager.SingleRun.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DabManager.SingleRun.Controllers;

[Authorize]
public class HomeController : Controller
{
    private readonly DabManagerDbContext _db;

    public HomeController(DabManagerDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var accountBalances = await _db.Accounts
            .Select(x => x.Balance)
            .ToListAsync();

        var model = new DashboardViewModel
        {
            BankCount = await _db.Banks.CountAsync(),
            AccountCount = await _db.Accounts.CountAsync(),
            DabCount = await _db.Dabs.CountAsync(),
            TransactionCount = await _db.Transactions.CountAsync(),
            TotalBalance = accountBalances.Sum(),
            TotalCashLevel = await _db.Dabs.Select(x => x.CashLevel).DefaultIfEmpty().SumAsync(),
            LatestTransactions = await _db.Transactions
                .Include(x => x.Account)
                .Include(x => x.Dab)
                .OrderByDescending(x => x.CreatedAt)
                .Take(5)
                .ToListAsync()
        };

        return View(model);
    }
}
