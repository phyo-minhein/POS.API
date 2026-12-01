using System.ComponentModel.DataAnnotations;

namespace POS.API.Dtos.Auth;

public class RefreshTokenRequestDto
{
    [Required]
    public string RefreshToken { get; set; } = string.Empty;
}
