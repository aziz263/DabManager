using DabManager.SingleRun.Infrastructure;
using DabManager.SingleRun.Modules.Dabs.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace DabManager.SingleRun.Controllers.Api;

[ApiController]
[Route("api/dabs")]
public class DabsApiController : ControllerBase
{
    private readonly DabManagerDbContext _db;

    public DabsApiController(DabManagerDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? search, [FromQuery] string? status)
    {
        var query = _db.Dabs.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var value = search.Trim();
            query = query.Where(d => d.Code.Contains(value) || d.Location.Contains(value));
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(d => d.Status == status);
        }

        var dabs = await query
            .OrderBy(d => d.Code)
            .Select(d => new
            {
                d.Id,
                d.Code,
                d.Location,
                d.Status,
                d.CashLevel,
                transactionsCount = d.Transactions.Count
            })
            .ToListAsync();

        return Ok(dabs);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var dab = await _db.Dabs
            .AsNoTracking()
            .Where(d => d.Id == id)
            .Select(d => new
            {
                d.Id,
                d.Code,
                d.Location,
                d.Status,
                d.CashLevel,
                transactions = d.Transactions.OrderByDescending(t => t.CreatedAt).Select(t => new
                {
                    t.Id,
                    t.Type,
                    t.Label,
                    t.Amount,
                    t.CreatedAt
                })
            })
            .FirstOrDefaultAsync();

        return dab is null ? NotFound() : Ok(dab);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] DabTerminalRequest request)
    {
        var dab = new DabTerminal
        {
            Code = request.Code.Trim(),
            Location = request.Location.Trim(),
            Status = request.Status.Trim(),
            CashLevel = request.CashLevel
        };

        _db.Dabs.Add(dab);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = dab.Id }, dab);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] DabTerminalRequest request)
    {
        var dab = await _db.Dabs.FindAsync(id);
        if (dab is null)
        {
            return NotFound();
        }

        dab.Code = request.Code.Trim();
        dab.Location = request.Location.Trim();
        dab.Status = request.Status.Trim();
        dab.CashLevel = request.CashLevel;

        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var dab = await _db.Dabs.FindAsync(id);
        if (dab is null)
        {
            return NotFound();
        }

        _db.Dabs.Remove(dab);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}

public class DabTerminalRequest
{
    [Required]
    [StringLength(30, MinimumLength = 3)]
    public string Code { get; set; } = string.Empty;

    [Required]
    [StringLength(160)]
    public string Location { get; set; } = string.Empty;

    [Required]
    [RegularExpression("Online|Maintenance|Offline")]
    public string Status { get; set; } = "Online";

    [Range(0, 100)]
    public int CashLevel { get; set; }
}
