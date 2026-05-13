using DabManager.SingleRun.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DabManager.SingleRun.Controllers.Api;

[ApiController]
[Route("api/statistics")]
public class StatisticsApiController : ControllerBase
{
    private readonly DabManagerDbContext _db;

    public StatisticsApiController(DabManagerDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var totalAmount = await _db.Transactions.SumAsync(t => (decimal?)t.Amount) ?? 0m;
        var withdrawals = await _db.Transactions.Where(t => t.Type == "Retrait").CountAsync();
        var transfers = await _db.Transactions.Where(t => t.Type == "Transfert").CountAsync();

        var transactionsByType = await _db.Transactions
            .GroupBy(t => t.Type)
            .Select(g => new { type = g.Key, count = g.Count(), totalAmount = g.Sum(t => t.Amount) })
            .ToListAsync();

        var dabsByStatus = await _db.Dabs
            .GroupBy(d => d.Status)
            .Select(g => new { status = g.Key, count = g.Count() })
            .ToListAsync();

        return Ok(new
        {
            banks = await _db.Banks.CountAsync(),
            accounts = await _db.Accounts.CountAsync(),
            cards = await _db.Cards.CountAsync(),
            dabs = await _db.Dabs.CountAsync(),
            transactions = await _db.Transactions.CountAsync(),
            auditLogs = await _db.AuditLogs.CountAsync(),
            totalAmount,
            withdrawals,
            transfers,
            transactionsByType,
            dabsByStatus
        });
    }
}
