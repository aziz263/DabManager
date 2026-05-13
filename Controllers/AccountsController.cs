using DabManager.SingleRun.Infrastructure;
using DabManager.SingleRun.Modules.Accounts.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace DabManager.SingleRun.Controllers;

[Authorize(Roles = AppRoles.Admin)]
public class AccountsController : Controller
{
    private readonly DabManagerDbContext _db;

    public AccountsController(DabManagerDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var accounts = await _db.Accounts
            .Include(x => x.Bank)
            .Include(x => x.Cards)
            .OrderBy(x => x.Owner)
            .ToListAsync();
        return View(accounts);
    }

    public async Task<IActionResult> Create()
    {
        await PrepareBanksAsync();
        return View(new BankAccount { Type = "Courant" });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(BankAccount account)
    {
        if (!ModelState.IsValid)
        {
            await PrepareBanksAsync(account.BankId);
            return View(account);
        }

        _db.Accounts.Add(account);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var account = await _db.Accounts.FindAsync(id);
        if (account is null)
        {
            return NotFound();
        }

        await PrepareBanksAsync(account.BankId);
        return View(account);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, BankAccount account)
    {
        if (id != account.Id)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            await PrepareBanksAsync(account.BankId);
            return View(account);
        }

        _db.Update(account);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var account = await _db.Accounts.Include(x => x.Bank).FirstOrDefaultAsync(x => x.Id == id);
        if (account is null)
        {
            return NotFound();
        }

        return View(account);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var account = await _db.Accounts.FindAsync(id);
        if (account is not null)
        {
            _db.Accounts.Remove(account);
            await _db.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task PrepareBanksAsync(int? selectedId = null)
    {
        var banks = await _db.Banks.OrderBy(x => x.Name).ToListAsync();
        ViewBag.BankId = new SelectList(banks, "Id", "Name", selectedId);
    }
}
