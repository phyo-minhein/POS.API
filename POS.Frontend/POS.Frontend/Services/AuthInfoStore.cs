using System.Text.Json;
using Microsoft.JSInterop;
using POS.Frontend.Models;

namespace POS.Frontend.Services;

public class AuthInfoStore
{
    private const string StorageKey = "authinfo";
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly IJSRuntime _js;

    public AuthInfoStore(IJSRuntime js)
    {
        _js = js;
    }

    public LoginModel? AuthInfo { get; private set; }
    public bool IsAdmin => AuthInfo?.Role == "Admin";

    public async Task RestoreAsync()
    {
        var authInfo = await ReadAsync();
        AuthInfo ??= authInfo;
    }

    public async Task SaveAsync(LoginModel authInfo)
    {
        var json = JsonSerializer.Serialize(authInfo, JsonOptions);
        try
        {
            await _js.InvokeVoidAsync("localStorage.setItem", StorageKey, json);
            AuthInfo = authInfo;
        }
        catch (Exception exception) when (exception is JSException or JSDisconnectedException)
        {
            throw new InvalidOperationException("Could not save the login in browser storage.", exception);
        }
    }

    public async Task<LoginModel?> ReadAsync()
    {
        try
        {
            var json = await _js.InvokeAsync<string?>("localStorage.getItem", StorageKey);
            return string.IsNullOrWhiteSpace(json)
                ? null
                : JsonSerializer.Deserialize<LoginModel>(json, JsonOptions);
        }
        catch (JsonException)
        {
            return null;
        }
        catch (Exception exception) when (exception is JSException or JSDisconnectedException)
        {
            throw new InvalidOperationException("Could not read the login from browser storage.", exception);
        }
    }

    public async Task ClearAsync()
    {
        try
        {
            await _js.InvokeVoidAsync("localStorage.removeItem", StorageKey);
            AuthInfo = null;
        }
        catch (Exception exception) when (exception is JSException or JSDisconnectedException)
        {
            throw new InvalidOperationException("Could not clear the login from browser storage.", exception);
        }
    }
}
