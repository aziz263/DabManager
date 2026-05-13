using DabManager.SingleRun.Infrastructure;
using DabManager.SingleRun.Modules.Identity.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace DabManager.SingleRun.Controllers.Api;

[ApiController]
[Route("api/auth")]
public class AuthApiController : ControllerBase
{
    private readonly UserManager<AppUser> _userManager;
    private readonly SignInManager<AppUser> _signInManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public AuthApiController(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager, RoleManager<IdentityRole> roleManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _roleManager = roleManager;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] ApiRegisterRequest request)
    {
        var role = string.IsNullOrWhiteSpace(request.Role) ? AppRoles.User : request.Role.Trim();
        if (role != AppRoles.Admin && role != AppRoles.User)
        {
            return BadRequest(new { message = "Role invalide. Utilisez Admin ou User." });
        }

        if (!await _roleManager.RoleExistsAsync(role))
        {
            await _roleManager.CreateAsync(new IdentityRole(role));
        }

        var user = new AppUser
        {
            UserName = request.Login.Trim(),
            Email = string.IsNullOrWhiteSpace(request.Email) ? $"{request.Login.Trim()}@dab.local" : request.Email.Trim(),
            FullName = request.FullName.Trim(),
            EmailConfirmed = true
        };

        var result = await _userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
        {
            return BadRequest(new { errors = result.Errors.Select(e => e.Description) });
        }

        await _userManager.AddToRoleAsync(user, role);
        return Ok(new { user.Id, login = user.UserName, user.Email, user.FullName, role });
    }

    [HttpPost("login-check")]
    public async Task<IActionResult> LoginCheck([FromBody] ApiLoginRequest request)
    {
        var result = await _signInManager.PasswordSignInAsync(request.Login.Trim(), request.Password, isPersistent: false, lockoutOnFailure: false);
        if (!result.Succeeded)
        {
            return Unauthorized(new { message = "Login ou mot de passe incorrect." });
        }

        var user = await _userManager.FindByNameAsync(request.Login.Trim());
        var roles = user is null ? Array.Empty<string>() : await _userManager.GetRolesAsync(user);
        return Ok(new { authenticated = true, login = request.Login.Trim(), roles });
    }
}

public class ApiRegisterRequest
{
    [Required]
    [StringLength(50, MinimumLength = 3)]
    public string Login { get; set; } = string.Empty;

    [Required]
    [StringLength(100, MinimumLength = 6)]
    public string Password { get; set; } = string.Empty;

    [Required]
    [StringLength(80)]
    public string FullName { get; set; } = string.Empty;

    [EmailAddress]
    [StringLength(120)]
    public string? Email { get; set; }

    [RegularExpression("Admin|User")]
    public string Role { get; set; } = AppRoles.User;
}

public class ApiLoginRequest
{
    [Required]
    public string Login { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}
