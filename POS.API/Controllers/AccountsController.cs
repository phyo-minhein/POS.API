using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using POS.API.Dtos.Auth;
using POS.API.Services;

namespace POS.API.Controllers;

[ApiController]
[Route("api/accounts")]
[Authorize(Policy = BusinessAccess.Policy, Roles = BusinessAccess.Admin)]
public class AccountsController(AuthService authService) : BaseController
{
    [HttpGet]
    public async Task<IActionResult> GetAccountsAsync(CancellationToken cancellationToken) =>
        Execute(await authService.GetAccountsAsync(cancellationToken));

    [HttpPost]
    public async Task<IActionResult> CreateAccountAsync(
        CreateAccountRequestDto request,
        CancellationToken cancellationToken) =>
        Execute(await authService.CreateAccountAsync(request, cancellationToken));
}
