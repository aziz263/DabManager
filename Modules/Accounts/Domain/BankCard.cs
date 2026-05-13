using System.ComponentModel.DataAnnotations;

namespace DabManager.SingleRun.Modules.Accounts.Domain;

public class BankCard
{
    public int Id { get; set; }

    [Required]
    [StringLength(30, MinimumLength = 4)]
    public string Number { get; set; } = string.Empty;

    public DateTime ExpiresAt { get; set; }
    public bool Active { get; set; } = true;

    [Range(1, int.MaxValue)]
    public int AccountId { get; set; }

    public BankAccount? Account { get; set; }
}
