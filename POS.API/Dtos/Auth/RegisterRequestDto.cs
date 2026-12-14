using System.ComponentModel.DataAnnotations;

namespace POS.API.Dtos.Auth;

public class RegisterRequestDto
{
    [Required]
    [EmailAddress]
    [StringLength(254)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [StringLength(256, MinimumLength = 5)]
    public string Password { get; set; } = string.Empty;

    [Required]
    [StringLength(150)]
    public string BusinessName { get; set; } = string.Empty;

    [Required]
    [StringLength(250)]
    public string Address { get; set; } = string.Empty;

    [Required]
    [Phone]
    [StringLength(32)]
    public string PhoneNumber { get; set; } = string.Empty;
}
