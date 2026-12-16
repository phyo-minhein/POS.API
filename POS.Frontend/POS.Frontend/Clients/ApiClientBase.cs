using System.Net.Http.Json;
using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using POS.Frontend.Models;
using POS.Frontend.Services;

namespace POS.Frontend.Clients;

public abstract class ApiClientBase
{
    private readonly HttpClient _httpClient;
    private readonly AccessTokenService? _accessTokenService;

    protected ApiClientBase(HttpClient httpClient, AccessTokenService? accessTokenService = null)
    {
        _httpClient = httpClient;
        _accessTokenService = accessTokenService;
    }

    protected async Task<Result<T>> SendAsync<T>(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        using (request)
        {
            if (_accessTokenService is not null)
            {
                var accessToken = await _accessTokenService.GetAccessTokenAsync(cancellationToken);
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
            }

            HttpResponseMessage response;

            try
            {
                response = await _httpClient.SendAsync(request, cancellationToken);
            }
            catch (OperationCanceledException exception) when (!cancellationToken.IsCancellationRequested)
            {
                throw new ApiException(
                    "The API took too long to respond. Please try again.",
                    innerException: exception);
            }
            catch (HttpRequestException exception)
            {
                throw new ApiException(
                    "The API is unavailable. Make sure it is running and try again.",
                    innerException: exception);
            }

            using (response)
            {
                if (response.StatusCode == HttpStatusCode.Unauthorized)
                {
                    throw new ApiException("Please log in to continue.", response.StatusCode);
                }

                if (response.StatusCode == HttpStatusCode.Forbidden)
                {
                    throw new ApiException("You don’t have permission to do that.", response.StatusCode);
                }

                Result<T>? result;

                try
                {
                    result = await response.Content.ReadFromJsonAsync<Result<T>>(
                        cancellationToken: cancellationToken);
                }
                catch (JsonException exception)
                {
                    throw new ApiException(
                        "The API returned an unreadable response.",
                        response.StatusCode,
                        exception);
                }
                catch (NotSupportedException exception)
                {
                    throw new ApiException(
                        "The API returned an unsupported response.",
                        response.StatusCode,
                        exception);
                }

                if (result is null)
                {
                    throw new ApiException(
                        "The API returned an empty response.",
                        response.StatusCode);
                }

                return result;
            }
        }
    }
}
