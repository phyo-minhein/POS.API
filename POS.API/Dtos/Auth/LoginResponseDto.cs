namespace POS.API.Dtos.Auth;

public class LoginResponseDto
{
    public string AccessToken { get; set; } = string.Empty;

    public string RefreshToken { get; set; } = string.Empty;

    public DateTime ExpiresAtUtc { get; set; }

    public string UserName { get; set; } = string.Empty;

    public List<string> Roles { get; set; } = [];
}
