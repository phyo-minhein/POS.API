using System.Net;
using Microsoft.AspNetCore.Components;
using POS.Frontend.Clients;
using POS.Frontend.Models;

namespace POS.Frontend.Services;

public class AccessTokenService
{
    private readonly AuthInfoStore _authInfoStore;
    private readonly AuthClient _authClient;
    private readonly NavigationManager _navigation;
    private Task<string>? _refreshTask;
    private LoginModel? _refreshingAuthInfo;
    private bool _isLoggingOut;

    public AccessTokenService(AuthInfoStore authInfoStore, AuthClient authClient, NavigationManager navigation)
    {
        _authInfoStore = authInfoStore;
        _authClient = authClient;
        _navigation = navigation;
    }

    public Task<string> GetAccessTokenAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var authInfo = _authInfoStore.AuthInfo;
        if (_isLoggingOut || authInfo is null)
        {
            throw new ApiException("Please log in to continue.", HttpStatusCode.Unauthorized);
        }

        if (!string.IsNullOrWhiteSpace(authInfo.AccessToken) && authInfo.ExpiresAtUtc > DateTime.UtcNow)
        {
            return Task.FromResult(authInfo.AccessToken);
        }

        if (_refreshTask is null || _refreshTask.IsCompleted)
        {
            _refreshingAuthInfo = authInfo;
            _refreshTask = RefreshAccessTokenAsync(authInfo);
        }

        // One caller can stop waiting without interrupting the shared refresh.
        return _refreshTask.WaitAsync(cancellationToken);
    }

    public async Task LogOutAsync()
    {
        if (_isLoggingOut)
        {
            return;
        }

        _isLoggingOut = true;
        try
        {
            if (_refreshTask is { IsCompleted: false } refreshTask)
            {
                try
                {
                    await refreshTask;
                }
                catch (ApiException)
                {
                    // Logout still clears storage if refresh could not finish.
                }
            }

            await _authInfoStore.ClearAsync();
            _navigation.NavigateTo("/login", replace: true);
        }
        finally
        {
            _isLoggingOut = false;
        }
    }

    private async Task<string> RefreshAccessTokenAsync(LoginModel authInfo)
    {
        try
        {
            var result = string.IsNullOrWhiteSpace(authInfo.RefreshToken)
                ? null
                : await _authClient.RefreshTokenAsync(authInfo.RefreshToken);
            if (_isLoggingOut || _authInfoStore.AuthInfo != authInfo)
            {
                throw new ApiException("Your login changed. Please try again.");
            }

            if (result is null || result.IsValidationError)
            {
                await _authInfoStore.ClearAsync();
                if (!_isLoggingOut)
                {
                    _navigation.NavigateTo("/login", replace: true);
                }

                throw new ApiException("Your session expired. Please log in again.", HttpStatusCode.Unauthorized);
            }

            if (!result.IsSuccess)
            {
                throw new ApiException(string.IsNullOrWhiteSpace(result.Message)
                    ? "Could not refresh your login. Please try again."
                    : result.Message);
            }

            if (result.Data is not { } refreshedAuthInfo ||
                string.IsNullOrWhiteSpace(refreshedAuthInfo.AccessToken) ||
                string.IsNullOrWhiteSpace(refreshedAuthInfo.RefreshToken) ||
                refreshedAuthInfo.ExpiresAtUtc <= DateTime.UtcNow)
            {
                throw new ApiException("The API did not return the refreshed login details.");
            }

            await _authInfoStore.SaveAsync(refreshedAuthInfo);
            if (_isLoggingOut)
            {
                throw new ApiException("Please log in to continue.", HttpStatusCode.Unauthorized);
            }

            return refreshedAuthInfo.AccessToken;
        }
        catch (InvalidOperationException exception)
        {
            throw new ApiException(exception.Message, innerException: exception);
        }
    }
}
