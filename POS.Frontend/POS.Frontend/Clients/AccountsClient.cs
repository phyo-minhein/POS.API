using System.Net.Http.Json;
using POS.Frontend.Models;
using POS.Frontend.Services;

namespace POS.Frontend.Clients;

public class AccountsClient : ApiClientBase
{
    public AccountsClient(HttpClient httpClient, AccessTokenService accessTokenService)
        : base(httpClient, accessTokenService)
    {
    }

    public Task<Result<List<AccountModel>>> GetAccountsAsync(CancellationToken cancellationToken = default) =>
        SendAsync<List<AccountModel>>(new HttpRequestMessage(HttpMethod.Get, "api/accounts"), cancellationToken);

    public Task<Result<bool>> CreateAccountAsync(
        AccountFormModel account,
        CancellationToken cancellationToken = default) =>
        SendAsync<bool>(
            new HttpRequestMessage(HttpMethod.Post, "api/accounts")
            {
                Content = JsonContent.Create(account)
            },
            cancellationToken);
}
