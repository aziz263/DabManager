using DabManager.SingleRun.Modules.Accounts.Domain;
using System.ComponentModel.DataAnnotations;

namespace DabManager.SingleRun.Modules.Banks.Domain;

public class Bank
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Le code banque est obligatoire")]
    [StringLength(20, MinimumLength = 2, ErrorMessage = "Le code doit contenir entre 2 et 20 caracteres")]
    public string Code { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le nom est obligatoire")]
    [StringLength(100, ErrorMessage = "Le nom ne doit pas depasser 100 caracteres")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "L'email est obligatoire")]
    [EmailAddress(ErrorMessage = "Email invalide")]
    [StringLength(120)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "La rue est obligatoire")]
    [StringLength(160)]
    public string Street { get; set; } = string.Empty;

    [Required(ErrorMessage = "La ville est obligatoire")]
    [StringLength(80)]
    public string City { get; set; } = string.Empty;

    public List<BankAccount> Accounts { get; set; } = new();
}
