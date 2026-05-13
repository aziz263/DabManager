using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace DabManager.SingleRun.Modules.Identity.Domain;

public class AppUser : IdentityUser
{
    [Required(ErrorMessage = "Le nom complet est obligatoire")]
    [StringLength(80, ErrorMessage = "Le nom complet ne doit pas depasser 80 caracteres")]
    public string FullName { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
