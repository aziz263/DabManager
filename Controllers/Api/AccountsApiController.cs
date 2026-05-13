using DabManager.SingleRun.Infrastructure;
using DabManager.SingleRun.Modules.Accounts.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace DabManager.SingleRun.Controllers.Api;

[ApiController]
[Route("api/accounts")]
public class AccountsApiController : ControllerBase
{
    private readonly DabManagerDbContext _db;

    public AccountsApiController(DabManagerDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? search, [FromQuery] string? type, [FromQuery] int? bankId)
    {
        var query = _db.Accounts
            .AsNoTracking()
            .Include(a => a.Bank)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var value = search.Trim();
            query = query.Where(a => a.Number.Contains(value) || a.Owner.Contains(value) || (a.Bank != null && a.Bank.Name.Contains(value)));
        }

        if (!string.IsNullOrWhiteSpace(type))
        {
            query = query.Where(a => a.Type == type);
        }

        if (bankId.HasValue)
        {
            query = query.Where(a => a.BankId == bankId.Value);
        }

        var accounts = await query
            .OrderBy(a => a.Number)
            .Select(a => new
            {
                a.Id,
                a.Number,
                a.Owner,
                a.Type,
                a.Balance,
                a.BankId,
                bankName = a.Bank != null ? a.Bank.Name : null,
                cardsCount = a.Cards.Count,
                transactionsCount = a.Transactions.Count
            })
            .ToListAsync();

        return Ok(accounts);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var account = await _db.Accounts
            .AsNoTracking()
            .Where(a => a.Id == id)
            .Select(a => new
            {
                a.Id,
                a.Number,
                a.Owner,
                a.Type,
                a.Balance,
                a.BankId,
                bankName = a.Bank != null ? a.Bank.Name : null,
                cards = a.Cards.Select(c => new
                {
                    c.Id,
                    c.Number,
                    c.ExpiresAt,
                    c.Active
                }),
                transactions = a.Transactions.OrderByDescending(t => t.CreatedAt).Select(t => new
                {
                    t.Id,
                    t.Type,
                    t.Label,
                    t.Amount,
                    t.CreatedAt,
                    t.DestinationAccountNumber
                })
            })
            .FirstOrDefaultAsync();

        return account is null ? NotFound() : Ok(account);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] BankAccountRequest request)
    {
        if (!await _db.Banks.AnyAsync(b => b.Id == request.BankId))
        {
            return BadRequest(new { message = "BankId introuvable." });
        }

        var account = new BankAccount
        {
            Number = request.Number.Trim(),
            Owner = request.Owner.Trim(),
            Type = request.Type.Trim(),
            Balance = request.Balance,
            BankId = request.BankId
        };

        _db.Accounts.Add(account);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = account.Id }, account);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] BankAccountRequest request)
    {
        var account = await _db.Accounts.FindAsync(id);
        if (account is null)
        {
            return NotFound();
        }

        if (!await _db.Banks.AnyAsync(b => b.Id == request.BankId))
        {
            return BadRequest(new { message = "BankId introuvable." });
        }

        account.Number = request.Number.Trim();
        account.Owner = request.Owner.Trim();
        account.Type = request.Type.Trim();
        account.Balance = request.Balance;
        account.BankId = request.BankId;

        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var account = await _db.Accounts.FindAsync(id);
        if (account is null)
        {
            return NotFound();
        }

        _db.Accounts.Remove(account);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}

public class BankAccountRequest
{
    [Required]
    [StringLength(30, MinimumLength = 4)]
    public string Number { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Owner { get; set; } = string.Empty;

    [Required]
    [RegularExpression("Courant|Epargne")]
    public string Type { get; set; } = "Courant";

    [Range(0, 999999999)]
    public decimal Balance { get; set; }

    [Range(1, int.MaxValue)]
    public int BankId { get; set; }
}
