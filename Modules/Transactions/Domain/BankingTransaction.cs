using DabManager.SingleRun.Modules.Accounts.Domain;
using DabManager.SingleRun.Modules.Dabs.Domain;
using System.ComponentModel.DataAnnotations;

namespace DabManager.SingleRun.Modules.Transactions.Domain;

public class BankingTransaction
{
    public int Id { get; set; }

    [Required]
    [RegularExpression("Retrait|Transfert", ErrorMessage = "Le type doit etre Retrait ou Transfert")]
    public string Type { get; set; } = "Retrait";

    [Required(ErrorMessage = "Le libelle est obligatoire")]
    [StringLength(160)]
    public string Label { get; set; } = string.Empty;

    [Range(0.001, 999999999, ErrorMessage = "Le montant doit etre superieur a 0")]
    public decimal Amount { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [StringLength(30)]
    public string? DestinationAccountNumber { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Le compte est obligatoire")]
    public int AccountId { get; set; }

    public BankAccount? Account { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Le DAB est obligatoire")]
    public int DabId { get; set; }

    public DabTerminal? Dab { get; set; }
}
