using System.ComponentModel.DataAnnotations;
namespace ChangeGuard.UI.Models;
public sealed class AddOrganisationMemberViewModel
{
    [Required, EmailAddress, StringLength(256)] public string Email { get; set; } = string.Empty;
    [Required] public string Role { get; set; } = "Developer";
}