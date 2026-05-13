using DabManager.SingleRun.Infrastructure;
using DabManager.SingleRun.Modules.Transactions.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace DabManager.SingleRun.Controllers.Api;

[ApiController]
[Route("api/transactions")]
public class TransactionsApiController : ControllerBase
{
    private readonly DabManagerDbContext _db;

    public TransactionsApiController(DabManagerDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] string? search,
        [FromQuery] string? type,
        [FromQuery] DateTime? date,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        [FromQuery] int? accountId,
        [FromQuery] int? dabId)
    {
        var query = _db.Transactions
            .AsNoTracking()
            .Include(t => t.Account)
            .Include(t => t.Dab)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var value = search.Trim();
            query = query.Where(t =>
                t.Label.Contains(value) ||
                t.Type.Contains(value) ||
                (t.DestinationAccountNumber != null && t.DestinationAccountNumber.Contains(value)) ||
                (t.Account != null && t.Account.Number.Contains(value)) ||
                (t.Dab != null && t.Dab.Code.Contains(value)) ||
                (t.Dab != null && t.Dab.Location.Contains(value)));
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

        if (from.HasValue)
        {
            query = query.Where(t => t.CreatedAt >= from.Value);
        }

        if (to.HasValue)
        {
            query = query.Where(t => t.CreatedAt <= to.Value);
        }

        if (accountId.HasValue)
        {
            query = query.Where(t => t.AccountId == accountId.Value);
        }

        if (dabId.HasValue)
        {
            query = query.Where(t => t.DabId == dabId.Value);
        }

        var transactions = await query
            .OrderByDescending(t => t.CreatedAt)
            .Select(t => new
            {
                t.Id,
                t.Type,
                t.Label,
                t.Amount,
                t.CreatedAt,
                t.DestinationAccountNumber,
                t.AccountId,
                accountNumber = t.Account != null ? t.Account.Number : null,
                accountOwner = t.Account != null ? t.Account.Owner : null,
                t.DabId,
                dabCode = t.Dab != null ? t.Dab.Code : null,
                dabLocation = t.Dab != null ? t.Dab.Location : null
            })
            .ToListAsync();

        return Ok(transactions);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var transaction = await _db.Transactions
            .AsNoTracking()
            .Where(t => t.Id == id)
            .Select(t => new
            {
                t.Id,
                t.Type,
                t.Label,
                t.Amount,
                t.CreatedAt,
                t.DestinationAccountNumber,
                t.AccountId,
                accountNumber = t.Account != null ? t.Account.Number : null,
                accountOwner = t.Account != null ? t.Account.Owner : null,
                t.DabId,
                dabCode = t.Dab != null ? t.Dab.Code : null,
                dabLocation = t.Dab != null ? t.Dab.Location : null
            })
            .FirstOrDefaultAsync();

        return transaction is null ? NotFound() : Ok(transaction);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] BankingTransactionRequest request)
    {
        if (!await _db.Accounts.AnyAsync(a => a.Id == request.AccountId))
        {
            return BadRequest(new { message = "AccountId introuvable." });
        }

        if (!await _db.Dabs.AnyAsync(d => d.Id == request.DabId))
        {
            return BadRequest(new { message = "DabId introuvable." });
        }

        var transaction = new BankingTransaction
        {
            Type = request.Type.Trim(),
            Label = request.Label.Trim(),
            Amount = request.Amount,
            CreatedAt = request.CreatedAt ?? DateTime.UtcNow,
            DestinationAccountNumber = string.IsNullOrWhiteSpace(request.DestinationAccountNumber) ? null : request.DestinationAccountNumber.Trim(),
            AccountId = request.AccountId,
            DabId = request.DabId
        };

        _db.Transactions.Add(transaction);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = transaction.Id }, transaction);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] BankingTransactionRequest request)
    {
        var transaction = await _db.Transactions.FindAsync(id);
        if (transaction is null)
        {
            return NotFound();
        }

        if (!await _db.Accounts.AnyAsync(a => a.Id == request.AccountId))
        {
            return BadRequest(new { message = "AccountId introuvable." });
        }

        if (!await _db.Dabs.AnyAsync(d => d.Id == request.DabId))
        {
            return BadRequest(new { message = "DabId introuvable." });
        }

        transaction.Type = request.Type.Trim();
        transaction.Label = request.Label.Trim();
        transaction.Amount = request.Amount;
        transaction.CreatedAt = request.CreatedAt ?? transaction.CreatedAt;
        transaction.DestinationAccountNumber = string.IsNullOrWhiteSpace(request.DestinationAccountNumber) ? null : request.DestinationAccountNumber.Trim();
        transaction.AccountId = request.AccountId;
        transaction.DabId = request.DabId;

        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var transaction = await _db.Transactions.FindAsync(id);
        if (transaction is null)
        {
            return NotFound();
        }

        _db.Transactions.Remove(transaction);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}

public class BankingTransactionRequest
{
    [Required]
    [RegularExpression("Retrait|Transfert")]
    public string Type { get; set; } = "Retrait";

    [Required]
    [StringLength(160)]
    public string Label { get; set; } = string.Empty;

    [Range(0.001, 999999999)]
    public decimal Amount { get; set; }

    public DateTime? CreatedAt { get; set; }

    [StringLength(30)]
    public string? DestinationAccountNumber { get; set; }

    [Range(1, int.MaxValue)]
    public int AccountId { get; set; }

    [Range(1, int.MaxValue)]
    public int DabId { get; set; }
}
