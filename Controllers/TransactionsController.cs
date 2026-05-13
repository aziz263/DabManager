using DabManager.SingleRun.Infrastructure;
using DabManager.SingleRun.Modules.Transactions.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace DabManager.SingleRun.Controllers;

[Authorize]
public class TransactionsController : Controller
{
    private readonly DabManagerDbContext _db;

    public TransactionsController(DabManagerDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index(string? q, DateTime? from, DateTime? to)
    {
        var query = _db.Transactions
            .Include(x => x.Account)
            .Include(x => x.Dab)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(q))
        {
            query = query.Where(x => x.Label.Contains(q) || x.Type.Contains(q) || (x.Account != null && x.Account.Number.Contains(q)));
        }

        if (from.HasValue)
        {
            query = query.Where(x => x.CreatedAt >= from.Value.Date);
        }

        if (to.HasValue)
        {
            query = query.Where(x => x.CreatedAt < to.Value.Date.AddDays(1));
        }

        ViewData["q"] = q;
        ViewData["from"] = from?.ToString("yyyy-MM-dd");
        ViewData["to"] = to?.ToString("yyyy-MM-dd");

        var transactions = await query.OrderByDescending(x => x.CreatedAt).ToListAsync();
        return View(transactions);
    }

    [Authorize(Roles = AppRoles.Admin)]
    public async Task<IActionResult> Create()
    {
        await PrepareListsAsync();
        return View(new BankingTransaction { Type = "Retrait", CreatedAt = DateTime.UtcNow });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = AppRoles.Admin)]
    public async Task<IActionResult> Create(BankingTransaction transaction)
    {
        if (!ModelState.IsValid)
        {
            await PrepareListsAsync(transaction.AccountId, transaction.DabId);
            return View(transaction);
        }

        _db.Transactions.Add(transaction);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = AppRoles.Admin)]
    public async Task<IActionResult> Edit(int id)
    {
        var transaction = await _db.Transactions.FindAsync(id);
        if (transaction is null)
        {
            return NotFound();
        }

        await PrepareListsAsync(transaction.AccountId, transaction.DabId);
        return View(transaction);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = AppRoles.Admin)]
    public async Task<IActionResult> Edit(int id, BankingTransaction transaction)
    {
        if (id != transaction.Id)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            await PrepareListsAsync(transaction.AccountId, transaction.DabId);
            return View(transaction);
        }

        _db.Update(transaction);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = AppRoles.Admin)]
    public async Task<IActionResult> Delete(int id)
    {
        var transaction = await _db.Transactions.Include(x => x.Account).Include(x => x.Dab).FirstOrDefaultAsync(x => x.Id == id);
        if (transaction is null)
        {
            return NotFound();
        }

        return View(transaction);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = AppRoles.Admin)]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var transaction = await _db.Transactions.FindAsync(id);
        if (transaction is not null)
        {
            _db.Transactions.Remove(transaction);
            await _db.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task PrepareListsAsync(int? accountId = null, int? dabId = null)
    {
        var accounts = await _db.Accounts.OrderBy(x => x.Number).ToListAsync();
        var dabs = await _db.Dabs.OrderBy(x => x.Code).ToListAsync();
        ViewBag.AccountId = new SelectList(accounts, "Id", "Number", accountId);
        ViewBag.DabId = new SelectList(dabs, "Id", "Code", dabId);
    }
}
