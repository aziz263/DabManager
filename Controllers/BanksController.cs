using DabManager.SingleRun.Infrastructure;
using DabManager.SingleRun.Modules.Banks.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DabManager.SingleRun.Controllers;

[Authorize(Roles = AppRoles.Admin)]
public class BanksController : Controller
{
    private readonly DabManagerDbContext _db;

    public BanksController(DabManagerDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var banks = await _db.Banks.Include(x => x.Accounts).OrderBy(x => x.Name).ToListAsync();
        return View(banks);
    }

    public IActionResult Create()
    {
        return View(new Bank());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Bank bank)
    {
        if (!ModelState.IsValid)
        {
            return View(bank);
        }

        _db.Banks.Add(bank);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var bank = await _db.Banks.FindAsync(id);
        if (bank is null)
        {
            return NotFound();
        }

        return View(bank);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Bank bank)
    {
        if (id != bank.Id)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(bank);
        }

        _db.Update(bank);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var bank = await _db.Banks.Include(x => x.Accounts).FirstOrDefaultAsync(x => x.Id == id);
        if (bank is null)
        {
            return NotFound();
        }

        return View(bank);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var bank = await _db.Banks.FindAsync(id);
        if (bank is not null)
        {
            _db.Banks.Remove(bank);
            await _db.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }
}
