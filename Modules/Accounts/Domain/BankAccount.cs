using DabManager.SingleRun.Modules.Banks.Domain;
using DabManager.SingleRun.Modules.Transactions.Domain;
using System.ComponentModel.DataAnnotations;

namespace DabManager.SingleRun.Modules.Accounts.Domain;

public class BankAccount
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Le numero du compte est obligatoire")]
    [StringLength(30, MinimumLength = 4)]
    public string Number { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le proprietaire est obligatoire")]
    [StringLength(100)]
    public string Owner { get; set; } = string.Empty;

    [Required]
    [RegularExpression("Courant|Epargne", ErrorMessage = "Le type doit etre Courant ou Epargne")]
    public string Type { get; set; } = "Courant";

    [Range(0, 999999999, ErrorMessage = "Le solde doit etre positif")]
    public decimal Balance { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "La banque est obligatoire")]
    public int BankId { get; set; }

    public Bank? Bank { get; set; }
    public List<BankCard> Cards { get; set; } = new();
    public List<BankingTransaction> Transactions { get; set; } = new();
}
