using DabManager.SingleRun.Modules.Transactions.Domain;
using System.ComponentModel.DataAnnotations;

namespace DabManager.SingleRun.Modules.Dabs.Domain;

public class DabTerminal
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Le code DAB est obligatoire")]
    [StringLength(30, MinimumLength = 3)]
    public string Code { get; set; } = string.Empty;

    [Required(ErrorMessage = "La localisation est obligatoire")]
    [StringLength(160)]
    public string Location { get; set; } = string.Empty;

    [Required]
    [RegularExpression("Online|Maintenance|Offline", ErrorMessage = "Statut invalide")]
    public string Status { get; set; } = "Online";

    [Range(0, 100, ErrorMessage = "Le niveau cash doit etre entre 0 et 100")]
    public int CashLevel { get; set; }

    public List<BankingTransaction> Transactions { get; set; } = new();
}
