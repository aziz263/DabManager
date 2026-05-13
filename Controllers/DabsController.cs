using DabManager.SingleRun.Infrastructure;
using DabManager.SingleRun.Modules.Dabs.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DabManager.SingleRun.Controllers;

[Authorize(Roles = AppRoles.Admin)]
public class DabsController : Controller
{
    private readonly DabManagerDbContext _db;

    public DabsController(DabManagerDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var dabs = await _db.Dabs.OrderByDescending(x => x.CashLevel).ToListAsync();
        return View(dabs);
    }

    public IActionResult Create()
    {
        return View(new DabTerminal { Status = "Online" });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(DabTerminal dab)
    {
        if (!ModelState.IsValid)
        {
            return View(dab);
        }

        _db.Dabs.Add(dab);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var dab = await _db.Dabs.FindAsync(id);
        if (dab is null)
        {
            return NotFound();
        }

        return View(dab);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, DabTerminal dab)
    {
        if (id != dab.Id)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(dab);
        }

        _db.Update(dab);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var dab = await _db.Dabs.FindAsync(id);
        if (dab is null)
        {
            return NotFound();
        }

        return View(dab);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var dab = await _db.Dabs.FindAsync(id);
        if (dab is not null)
        {
            _db.Dabs.Remove(dab);
            await _db.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }
}
