namespace POS.Models;

public class User
{
    public int Id { get; set; }

    public int BusinessId { get; set; }

    public Business Business { get; set; } = null!;

    public string Email { get; set; } = string.Empty;

    public string NormalizedEmail { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public string? RefreshTokenHash { get; set; }

    public DateTime? RefreshTokenExpiresAtUtc { get; set; }

    public bool IsActive { get; set; } = true;

    public UserRole? UserRole { get; set; }
}
