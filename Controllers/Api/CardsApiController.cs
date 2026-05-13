using DabManager.SingleRun.Infrastructure;
using DabManager.SingleRun.Modules.Accounts.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace DabManager.SingleRun.Controllers.Api;

[ApiController]
[Route("api/cards")]
public class CardsApiController : ControllerBase
{
    private readonly DabManagerDbContext _db;

    public CardsApiController(DabManagerDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int? accountId, [FromQuery] bool? active)
    {
        var query = _db.Cards.AsNoTracking().Include(c => c.Account).AsQueryable();

        if (accountId.HasValue)
        {
            query = query.Where(c => c.AccountId == accountId.Value);
        }

        if (active.HasValue)
        {
            query = query.Where(c => c.Active == active.Value);
        }

        var cards = await query
            .OrderBy(c => c.Number)
            .Select(c => new
            {
                c.Id,
                c.Number,
                c.ExpiresAt,
                c.Active,
                c.AccountId,
                accountNumber = c.Account != null ? c.Account.Number : null,
                accountOwner = c.Account != null ? c.Account.Owner : null
            })
            .ToListAsync();

        return Ok(cards);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var card = await _db.Cards
            .AsNoTracking()
            .Where(c => c.Id == id)
            .Select(c => new
            {
                c.Id,
                c.Number,
                c.ExpiresAt,
                c.Active,
                c.AccountId,
                accountNumber = c.Account != null ? c.Account.Number : null,
                accountOwner = c.Account != null ? c.Account.Owner : null
            })
            .FirstOrDefaultAsync();

        return card is null ? NotFound() : Ok(card);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] BankCardRequest request)
    {
        if (!await _db.Accounts.AnyAsync(a => a.Id == request.AccountId))
        {
            return BadRequest(new { message = "AccountId introuvable." });
        }

        var card = new BankCard
        {
            Number = request.Number.Trim(),
            ExpiresAt = request.ExpiresAt,
            Active = request.Active,
            AccountId = request.AccountId
        };

        _db.Cards.Add(card);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = card.Id }, card);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] BankCardRequest request)
    {
        var card = await _db.Cards.FindAsync(id);
        if (card is null)
        {
            return NotFound();
        }

        if (!await _db.Accounts.AnyAsync(a => a.Id == request.AccountId))
        {
            return BadRequest(new { message = "AccountId introuvable." });
        }

        card.Number = request.Number.Trim();
        card.ExpiresAt = request.ExpiresAt;
        card.Active = request.Active;
        card.AccountId = request.AccountId;

        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var card = await _db.Cards.FindAsync(id);
        if (card is null)
        {
            return NotFound();
        }

        _db.Cards.Remove(card);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}

public class BankCardRequest
{
    [Required]
    [StringLength(30, MinimumLength = 4)]
    public string Number { get; set; } = string.Empty;

    public DateTime ExpiresAt { get; set; } = DateTime.UtcNow.AddYears(3);

    public bool Active { get; set; } = true;

    [Range(1, int.MaxValue)]
    public int AccountId { get; set; }
}
