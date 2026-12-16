using System.ComponentModel.DataAnnotations;

namespace POS.Frontend.Models;

public class SignUpFormModel
{
    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    [StringLength(254)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required.")]
    [StringLength(256, MinimumLength = 5, ErrorMessage = "Use between 5 and 256 characters.")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please confirm your password.")]
    [Compare(nameof(Password), ErrorMessage = "Passwords must match.")]
    public string ConfirmPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Business name is required.")]
    [StringLength(150)]
    public string BusinessName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Business address is required.")]
    [StringLength(250)]
    public string Address { get; set; } = string.Empty;

    [Required(ErrorMessage = "Business phone is required.")]
    [Phone(ErrorMessage = "Enter a valid phone number.")]
    [StringLength(32)]
    public string PhoneNumber { get; set; } = string.Empty;
}
