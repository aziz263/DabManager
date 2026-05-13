using DabManager.SingleRun.Infrastructure;
using DabManager.SingleRun.Modules.Audit.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace DabManager.SingleRun.Controllers.Api;

[ApiController]
[Route("api/audits")]
public class AuditApiController : ControllerBase
{
    private readonly DabManagerDbContext _db;

    public AuditApiController(DabManagerDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? service, [FromQuery] string? level, [FromQuery] DateTime? from, [FromQuery] DateTime? to)
    {
        var query = _db.AuditLogs.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(service))
        {
            var value = service.Trim();
            query = query.Where(a => a.ServiceName.Contains(value));
        }

        if (!string.IsNullOrWhiteSpace(level))
        {
            query = query.Where(a => a.Level == level);
        }

        if (from.HasValue)
        {
            query = query.Where(a => a.CreatedAt >= from.Value);
        }

        if (to.HasValue)
        {
            query = query.Where(a => a.CreatedAt <= to.Value);
        }

        var audits = await query
            .OrderByDescending(a => a.CreatedAt)
            .Select(a => new
            {
                a.Id,
                a.ServiceName,
                a.Action,
                a.Level,
                a.CreatedAt
            })
            .ToListAsync();

        return Ok(audits);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var audit = await _db.AuditLogs.AsNoTracking().FirstOrDefaultAsync(a => a.Id == id);
        return audit is null ? NotFound() : Ok(audit);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] AuditLogRequest request)
    {
        var audit = new AuditLog
        {
            ServiceName = request.ServiceName.Trim(),
            Action = request.Action.Trim(),
            Level = request.Level.Trim(),
            CreatedAt = request.CreatedAt ?? DateTime.UtcNow
        };

        _db.AuditLogs.Add(audit);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = audit.Id }, audit);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var audit = await _db.AuditLogs.FindAsync(id);
        if (audit is null)
        {
            return NotFound();
        }

        _db.AuditLogs.Remove(audit);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}

public class AuditLogRequest
{
    [Required]
    [StringLength(80)]
    public string ServiceName { get; set; } = string.Empty;

    [Required]
    [StringLength(200)]
    public string Action { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    public string Level { get; set; } = "Info";

    public DateTime? CreatedAt { get; set; }
}
