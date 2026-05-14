// Helpers/HttpService.cs
// Updated: Added automatic JWT token refresh on 401 responses.

using Microsoft.Extensions.Options;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using TaskSalesManagement.Blazor.Configuration;
using TaskSalesManagement.Blazor.Models.Common;

namespace TaskSalesManagement.Blazor.Helpers
{
    public class HttpService
    {
        private readonly IHttpClientFactory _factory;
        private readonly TokenHelper _tokenHelper;
        private readonly ApiSettings _apiSettings;
        private readonly ILogger<HttpService> _logger;

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        public HttpService(
            IHttpClientFactory factory,
            TokenHelper tokenHelper,
            IOptions<ApiSettings> apiSettings,
            ILogger<HttpService> logger)
        {
            _factory = factory;
            _tokenHelper = tokenHelper;
            _apiSettings = apiSettings.Value;
            _logger = logger;
        }

        // ─────────────────────────────────────────────
        // GET
        // ─────────────────────────────────────────────
        public async Task<ApiResponse<T>> GetAsync<T>(string endpoint)
        {
            try
            {
                var client = await GetAuthenticatedClientAsync();
                var response = await client.GetAsync(endpoint);

                if (response.StatusCode ==
                    System.Net.HttpStatusCode.Unauthorized)
                {
                    if (await TryRefreshTokenAsync())
                    {
                        client = await GetAuthenticatedClientAsync();
                        response = await client.GetAsync(endpoint);
                    }
                }

                return await ReadResponseAsync<T>(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GET {Endpoint} failed", endpoint);
                return BuildErrorResponse<T>(ex.Message);
            }
        }

        // ─────────────────────────────────────────────
        // POST (authenticated)
        // ─────────────────────────────────────────────
        public async Task<ApiResponse<T>> PostAsync<T>(
            string endpoint, object? body = null)
        {
            try
            {
                var client = await GetAuthenticatedClientAsync();
                var content = SerializeBody(body);
                var response = await client.PostAsync(endpoint, content);

                if (response.StatusCode ==
                    System.Net.HttpStatusCode.Unauthorized)
                {
                    if (await TryRefreshTokenAsync())
                    {
                        client = await GetAuthenticatedClientAsync();
                        content = SerializeBody(body);
                        response = await client.PostAsync(endpoint, content);
                    }
                }

                return await ReadResponseAsync<T>(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "POST {Endpoint} failed", endpoint);
                return BuildErrorResponse<T>(ex.Message);
            }
        }

        // ─────────────────────────────────────────────
        // POST ANONYMOUS (login/register — no token)
        // ─────────────────────────────────────────────
        public async Task<ApiResponse<T>> PostAnonymousAsync<T>(
            string endpoint, object? body = null)
        {
            try
            {
                var client = _factory.CreateClient(_apiSettings.ClientName);
                var content = SerializeBody(body);
                var response = await client.PostAsync(endpoint, content);
                return await ReadResponseAsync<T>(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Anonymous POST {Endpoint} failed", endpoint);
                return BuildErrorResponse<T>(ex.Message);
            }
        }

        // ─────────────────────────────────────────────
        // PUT
        // ─────────────────────────────────────────────
        public async Task<ApiResponse<T>> PutAsync<T>(
            string endpoint, object? body = null)
        {
            try
            {
                var client = await GetAuthenticatedClientAsync();
                var content = SerializeBody(body);
                var response = await client.PutAsync(endpoint, content);

                if (response.StatusCode ==
                    System.Net.HttpStatusCode.Unauthorized)
                {
                    if (await TryRefreshTokenAsync())
                    {
                        client = await GetAuthenticatedClientAsync();
                        content = SerializeBody(body);
                        response = await client.PutAsync(endpoint, content);
                    }
                }

                return await ReadResponseAsync<T>(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "PUT {Endpoint} failed", endpoint);
                return BuildErrorResponse<T>(ex.Message);
            }
        }

        // ─────────────────────────────────────────────
        // PATCH
        // ─────────────────────────────────────────────
        public async Task<ApiResponse<object>> PatchAsync(
            string endpoint, object? body = null)
        {
            try
            {
                var client = await GetAuthenticatedClientAsync();
                var content = SerializeBody(body);
                var response = await client.PatchAsync(endpoint, content);

                if (response.StatusCode ==
                    System.Net.HttpStatusCode.Unauthorized)
                {
                    if (await TryRefreshTokenAsync())
                    {
                        client = await GetAuthenticatedClientAsync();
                        content = SerializeBody(body);
                        response = await client.PatchAsync(endpoint, content);
                    }
                }

                return await ReadResponseAsync<object>(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "PATCH {Endpoint} failed", endpoint);
                return BuildErrorResponse<object>(ex.Message);
            }
        }

        // ─────────────────────────────────────────────
        // DELETE
        // ─────────────────────────────────────────────
        public async Task<ApiResponse<object>> DeleteAsync(string endpoint)
        {
            try
            {
                var client = await GetAuthenticatedClientAsync();
                var response = await client.DeleteAsync(endpoint);

                if (response.StatusCode ==
                    System.Net.HttpStatusCode.Unauthorized)
                {
                    if (await TryRefreshTokenAsync())
                    {
                        client = await GetAuthenticatedClientAsync();
                        response = await client.DeleteAsync(endpoint);
                    }
                }

                return await ReadResponseAsync<object>(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "DELETE {Endpoint} failed", endpoint);
                return BuildErrorResponse<object>(ex.Message);
            }
        }

        // ─────────────────────────────────────────────
        // PRIVATE: Build Authenticated HttpClient
        // ─────────────────────────────────────────────
        private async Task<HttpClient> GetAuthenticatedClientAsync()
        {
            var client = _factory.CreateClient(_apiSettings.ClientName);
            var token = await _tokenHelper.GetAccessTokenAsync();

            if (!string.IsNullOrEmpty(token))
            {
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }

            return client;
        }

        // ─────────────────────────────────────────────
        // PRIVATE: Try Auto-Refresh JWT Token
        // Called when API returns 401 Unauthorized
        // ─────────────────────────────────────────────
        private async Task<bool> TryRefreshTokenAsync()
        {
            try
            {
                var accessToken = await _tokenHelper.GetAccessTokenAsync();
                var refreshToken = await _tokenHelper.GetRefreshTokenAsync();

                if (string.IsNullOrEmpty(accessToken) ||
                    string.IsNullOrEmpty(refreshToken))
                    return false;

                var body = new
                {
                    AccessToken = accessToken,
                    RefreshToken = refreshToken
                };

                var client = _factory.CreateClient(_apiSettings.ClientName);
                var content = SerializeBody(body);
                var response = await client.PostAsync(
                    "auth/refresh-token", content);

                if (!response.IsSuccessStatusCode)
                    return false;

                var json = await response.Content.ReadAsStringAsync();

                if (string.IsNullOrEmpty(json))
                    return false;

                var result = JsonSerializer.Deserialize<ApiResponse<Models.Auth.AuthResponse>>(json, JsonOptions);

                if (result?.Success == true && result.Data != null)
                {
                    await _tokenHelper.SaveTokensAsync(result.Data);
                    _logger.LogInformation("JWT token auto-refreshed.");
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Token auto-refresh failed.");
                return false;
            }
        }

        // ─────────────────────────────────────────────
        // PRIVATE: Read and Deserialize API Response
        // ─────────────────────────────────────────────
        private async Task<ApiResponse<T>> ReadResponseAsync<T>(
            HttpResponseMessage response)
        {
            var json = await response.Content.ReadAsStringAsync();

            if (string.IsNullOrEmpty(json))
            {
                return new ApiResponse<T>
                {
                    Success = response.IsSuccessStatusCode,
                    StatusCode = (int)response.StatusCode,
                    Message = response.IsSuccessStatusCode
                                     ? "Success"
                                     : response.ReasonPhrase ?? "Error"
                };
            }

            try
            {
                var result = JsonSerializer.Deserialize<ApiResponse<T>>(
                    json, JsonOptions);

                if (result != null)
                {
                    result.StatusCode = (int)response.StatusCode;
                    return result;
                }
            }
            catch (JsonException ex)
            {
                _logger.LogWarning(ex,
                    "Could not deserialize response: {Json}", json);
            }

            return new ApiResponse<T>
            {
                Success = response.IsSuccessStatusCode,
                StatusCode = (int)response.StatusCode,
                Message = response.IsSuccessStatusCode ? "Success" : json
            };
        }

        // ─────────────────────────────────────────────
        // PRIVATE: Serialize Request Body
        // ─────────────────────────────────────────────
        private static StringContent? SerializeBody(object? body)
        {
            if (body == null) return null;
            var json = JsonSerializer.Serialize(body, JsonOptions);
            return new StringContent(
                json, Encoding.UTF8, "application/json");
        }

        // ─────────────────────────────────────────────
        // PRIVATE: Build Error Response
        // ─────────────────────────────────────────────
        private static ApiResponse<T> BuildErrorResponse<T>(string message)
        {
            return new ApiResponse<T>
            {
                Success = false,
                StatusCode = 500,
                Message = "A network error occurred. Please try again.",
                Errors = new List<string> { message }
            };
        }
    }
}