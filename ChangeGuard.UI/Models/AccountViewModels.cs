using System.ComponentModel.DataAnnotations;
namespace ChangeGuard.UI.Models;
public sealed class RegisterViewModel
{
    [Required, StringLength(100, MinimumLength = 2)] public string DisplayName { get; set; } = string.Empty;
    [Required, EmailAddress, StringLength(256)] public string Email { get; set; } = string.Empty;
    [Required, DataType(DataType.Password), MinLength(12)] public string Password { get; set; } = string.Empty;
    [Required, DataType(DataType.Password), Compare(nameof(Password))] public string ConfirmPassword { get; set; } = string.Empty;
}
public sealed class LoginViewModel
{
    [Required, EmailAddress] public string Email { get; set; } = string.Empty;
    [Required, DataType(DataType.Password)] public string Password { get; set; } = string.Empty;
    public bool RememberMe { get; set; }
}
public sealed class CreateOrganisationViewModel
{
    [Required, StringLength(160, MinimumLength = 2)] public string Name { get; set; } = string.Empty;
}