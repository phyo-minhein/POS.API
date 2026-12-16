using System.Net.Http.Json;
using POS.Frontend.Models;

namespace POS.Frontend.Clients;

public class AuthClient : ApiClientBase
{
    public AuthClient(HttpClient httpClient) : base(httpClient)
    {
    }

    public Task<Result<LoginModel>> LoginAsync(LoginFormModel model, CancellationToken cancellationToken = default) =>
        SendAsync<LoginModel>(
            new HttpRequestMessage(HttpMethod.Post, "api/auth/login")
            {
                Content = JsonContent.Create(model)
            },
            cancellationToken);

    public Task<Result<bool>> RegisterAsync(SignUpFormModel model, CancellationToken cancellationToken = default) =>
        SendAsync<bool>(
            new HttpRequestMessage(HttpMethod.Post, "api/auth/register")
            {
                Content = JsonContent.Create(new
                {
                    model.Email,
                    model.Password,
                    model.BusinessName,
                    model.Address,
                    model.PhoneNumber
                })
            },
            cancellationToken);

    public Task<Result<LoginModel>> RefreshTokenAsync(string refreshToken, CancellationToken cancellationToken = default) =>
        SendAsync<LoginModel>(
            new HttpRequestMessage(HttpMethod.Post, "api/auth/refresh-token")
            {
                Content = JsonContent.Create(new { refreshToken })
            },
            cancellationToken);
}
