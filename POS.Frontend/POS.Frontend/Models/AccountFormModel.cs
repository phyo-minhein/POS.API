using System.ComponentModel.DataAnnotations;

namespace POS.Frontend.Models;

public class AccountFormModel
{
    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    [StringLength(254)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required.")]
    [StringLength(256, MinimumLength = 5, ErrorMessage = "Use between 5 and 256 characters.")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Select a role.")]
    public string Role { get; set; } = "Cashier";
}
