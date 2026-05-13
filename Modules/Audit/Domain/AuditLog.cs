using System.ComponentModel.DataAnnotations;

namespace DabManager.SingleRun.Modules.Audit.Domain;

public class AuditLog
{
    public int Id { get; set; }

    [Required]
    [StringLength(80)]
    public string ServiceName { get; set; } = string.Empty;

    [Required]
    [StringLength(200)]
    public string Action { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    public string Level { get; set; } = "Info";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
