using DabManager.SingleRun.Infrastructure;
using DabManager.SingleRun.Modules.Banks.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace DabManager.SingleRun.Controllers.Api;

[ApiController]
[Route("api/banks")]
public class BanksApiController : ControllerBase
{
    private readonly DabManagerDbContext _db;

    public BanksApiController(DabManagerDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? search)
    {
        var query = _db.Banks.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var value = search.Trim();
            query = query.Where(b => b.Code.Contains(value) || b.Name.Contains(value) || b.City.Contains(value));
        }

        var banks = await query
            .OrderBy(b => b.Name)
            .Select(b => new
            {
                b.Id,
                b.Code,
                b.Name,
                b.Email,
                b.Street,
                b.City,
                accountsCount = b.Accounts.Count
            })
            .ToListAsync();

        return Ok(banks);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var bank = await _db.Banks
            .AsNoTracking()
            .Where(b => b.Id == id)
            .Select(b => new
            {
                b.Id,
                b.Code,
                b.Name,
                b.Email,
                b.Street,
                b.City,
                accounts = b.Accounts.Select(a => new
                {
                    a.Id,
                    a.Number,
                    a.Owner,
                    a.Type,
                    a.Balance
                })
            })
            .FirstOrDefaultAsync();

        return bank is null ? NotFound() : Ok(bank);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] BankRequest request)
    {
        var bank = new Bank
        {
            Code = request.Code.Trim(),
            Name = request.Name.Trim(),
            Email = request.Email.Trim(),
            Street = request.Street.Trim(),
            City = request.City.Trim()
        };

        _db.Banks.Add(bank);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = bank.Id }, bank);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] BankRequest request)
    {
        var bank = await _db.Banks.FindAsync(id);
        if (bank is null)
        {
            return NotFound();
        }

        bank.Code = request.Code.Trim();
        bank.Name = request.Name.Trim();
        bank.Email = request.Email.Trim();
        bank.Street = request.Street.Trim();
        bank.City = request.City.Trim();

        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var bank = await _db.Banks.FindAsync(id);
        if (bank is null)
        {
            return NotFound();
        }

        _db.Banks.Remove(bank);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}

public class BankRequest
{
    [Required]
    [StringLength(20, MinimumLength = 2)]
    public string Code { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(120)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [StringLength(160)]
    public string Street { get; set; } = string.Empty;

    [Required]
    [StringLength(80)]
    public string City { get; set; } = string.Empty;
}
