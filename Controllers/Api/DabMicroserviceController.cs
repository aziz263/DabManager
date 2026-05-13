using DabManager.SingleRun.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DabManager.SingleRun.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
public class DabMicroserviceController : ControllerBase
{
    private readonly DabManagerDbContext _db;

    public DabMicroserviceController(DabManagerDbContext db)
    {
        _db = db;
    }

    [HttpGet("health")]
    public IActionResult Health()
    {
        return Ok(new
        {
            status = "OK",
            application = "DabManager",
            timestampUtc = DateTime.UtcNow
        });
    }

    [HttpGet("statistics")]
    public async Task<IActionResult> Statistics()
    {
        var totalAmount = await _db.Transactions.SumAsync(t => (decimal?)t.Amount) ?? 0m;

        return Ok(new
        {
            banks = await _db.Banks.CountAsync(),
            accounts = await _db.Accounts.CountAsync(),
            dabs = await _db.Dabs.CountAsync(),
            transactions = await _db.Transactions.CountAsync(),
            totalAmount
        });
    }

    [HttpGet("transactions")]
    public async Task<IActionResult> Transactions(
        [FromQuery] string? search,
        [FromQuery] string? type,
        [FromQuery] DateTime? date)
    {
        var query = _db.Transactions
            .Include(t => t.Account)
            .Include(t => t.Dab)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var value = search.Trim();
            query = query.Where(t =>
                t.Label.Contains(value) ||
                t.Type.Contains(value) ||
                (t.Account != null && t.Account.Number.Contains(value)) ||
                (t.Dab != null && t.Dab.Code.Contains(value)));
        }

        if (!string.IsNullOrWhiteSpace(type))
        {
            query = query.Where(t => t.Type == type);
        }

        if (date.HasValue)
        {
            var start = date.Value.Date;
            var end = start.AddDays(1);
            query = query.Where(t => t.CreatedAt >= start && t.CreatedAt < end);
        }

        var results = await query
            .OrderByDescending(t => t.CreatedAt)
            .Select(t => new
            {
                t.Id,
                t.Type,
                t.Label,
                t.Amount,
                t.CreatedAt,
                accountNumber = t.Account != null ? t.Account.Number : null,
                dabCode = t.Dab != null ? t.Dab.Code : null,
                dabLocation = t.Dab != null ? t.Dab.Location : null
            })
            .ToListAsync();

        return Ok(results);
    }

    [HttpGet("dabs")]
    public async Task<IActionResult> Dabs()
    {
        var dabs = await _db.Dabs
            .OrderBy(d => d.Code)
            .Select(d => new
            {
                d.Id,
                d.Code,
                d.Location,
                d.Status,
                d.CashLevel
            })
            .ToListAsync();

        return Ok(dabs);
    }
}
