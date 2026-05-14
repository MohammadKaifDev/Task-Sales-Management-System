// Helpers/TokenHelper.cs
// Handles all JWT token operations:
//   - Store / retrieve / delete token from ProtectedLocalStorage
//   - Parse JWT claims (userId, name, role, expiry)
//   - Check token expiry
//
// ProtectedLocalStorage encrypts data in the browser using
// ASP.NET Core Data Protection — safer than plain localStorage.

using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using Microsoft.Extensions.Options;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using TaskSalesManagement.Blazor.Configuration;
using TaskSalesManagement.Blazor.Models.Auth;

namespace TaskSalesManagement.Blazor.Helpers
{
    public class TokenHelper
    {
        private readonly ProtectedLocalStorage _storage;
        private readonly AppSettings           _appSettings;
        private readonly ILogger<TokenHelper>  _logger;

        public TokenHelper(
            ProtectedLocalStorage          storage,
            IOptions<AppSettings>          appSettings,
            ILogger<TokenHelper>           logger)
        {
            _storage     = storage;
            _appSettings = appSettings.Value;
            _logger      = logger;
        }

        // ─────────────────────────────────────────────
        // SAVE TOKENS
        // Called after successful login
        // ─────────────────────────────────────────────
        public async Task SaveTokensAsync(AuthResponse authResponse)
        {
            try
            {
                // Save access token
                await _storage.SetAsync(
                    _appSettings.TokenStorageKey,
                    authResponse.AccessToken);

                // Save refresh token if it exists (RememberMe = true)
                if (!string.IsNullOrEmpty(authResponse.RefreshToken))
                {
                    await _storage.SetAsync(
                        _appSettings.RefreshTokenStorageKey,
                        authResponse.RefreshToken);
                }

                // Save current user info as JSON
                var userJson = System.Text.Json.JsonSerializer.Serialize(
                    new CurrentUser
                    {
                        UserId     = authResponse.UserId,
                        FullName   = authResponse.FullName,
                        Email      = authResponse.Email,
                        Role       = authResponse.Role,
                        EmployeeId = authResponse.EmployeeId
                    });

                await _storage.SetAsync(
                    _appSettings.UserStorageKey,
                    userJson);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to save tokens to storage");
            }
        }

        // ─────────────────────────────────────────────
        // GET ACCESS TOKEN
        // Returns null if not found or storage error
        // ─────────────────────────────────────────────
        public async Task<string?> GetAccessTokenAsync()
        {
            try
            {
                var result = await _storage.GetAsync<string>(
                    _appSettings.TokenStorageKey);

                return result.Success ? result.Value : null;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Could not retrieve access token");
                return null;
            }
        }

        // ─────────────────────────────────────────────
        // GET REFRESH TOKEN
        // ─────────────────────────────────────────────
        public async Task<string?> GetRefreshTokenAsync()
        {
            try
            {
                var result = await _storage.GetAsync<string>(
                    _appSettings.RefreshTokenStorageKey);

                return result.Success ? result.Value : null;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Could not retrieve refresh token");
                return null;
            }
        }

        // ─────────────────────────────────────────────
        // GET CURRENT USER
        // Deserializes stored user JSON back to CurrentUser
        // ─────────────────────────────────────────────
        public async Task<CurrentUser?> GetCurrentUserAsync()
        {
            try
            {
                var result = await _storage.GetAsync<string>(
                    _appSettings.UserStorageKey);

                if (!result.Success || string.IsNullOrEmpty(result.Value))
                    return null;

                return System.Text.Json.JsonSerializer.Deserialize<CurrentUser>(
                    result.Value);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Could not retrieve current user");
                return null;
            }
        }

        // ─────────────────────────────────────────────
        // CLEAR TOKENS
        // Called on logout
        // ─────────────────────────────────────────────
        public async Task ClearTokensAsync()
        {
            try
            {
                await _storage.DeleteAsync(_appSettings.TokenStorageKey);
                await _storage.DeleteAsync(_appSettings.RefreshTokenStorageKey);
                await _storage.DeleteAsync(_appSettings.UserStorageKey);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to clear tokens from storage");
            }
        }

        // ─────────────────────────────────────────────
        // IS TOKEN VALID (not expired)
        // ─────────────────────────────────────────────
        public async Task<bool> IsTokenValidAsync()
        {
            try
            {
                var token = await GetAccessTokenAsync();

                if (string.IsNullOrEmpty(token))
                    return false;

                var expiry = GetTokenExpiry(token);

                if (expiry == null)
                    return false;

                // Add 30-second buffer to avoid edge cases
                return expiry.Value > DateTime.UtcNow.AddSeconds(30);
            }
            catch
            {
                return false;
            }
        }

        // ─────────────────────────────────────────────
        // GET CLAIMS FROM TOKEN
        // Parses the JWT and returns ClaimsPrincipal
        // Used by AppAuthStateProvider
        // ─────────────────────────────────────────────
        public ClaimsPrincipal? GetClaimsPrincipal(string token)
        {
            try
            {
                var handler = new JwtSecurityTokenHandler();

                if (!handler.CanReadToken(token))
                    return null;

                var jwtToken = handler.ReadJwtToken(token);

                // Check expiry
                if (jwtToken.ValidTo < DateTime.UtcNow)
                    return null;

                // Build ClaimsIdentity from JWT claims
                var claims = new List<Claim>();

                foreach (var claim in jwtToken.Claims)
                {
                    // Map JWT claim types to .NET claim types
                    var claimType = claim.Type switch
                    {
                        "sub"   => ClaimTypes.NameIdentifier,
                        "email" => ClaimTypes.Email,
                        "name"  => ClaimTypes.Name,
                        "role"  => ClaimTypes.Role,
                        _       => claim.Type
                    };

                    claims.Add(new Claim(claimType, claim.Value));
                }

                var identity  = new ClaimsIdentity(claims, "jwt");
                return new ClaimsPrincipal(identity);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to parse JWT claims");
                return null;
            }
        }

        // ─────────────────────────────────────────────
        // GET TOKEN EXPIRY DATE
        // ─────────────────────────────────────────────
        public DateTime? GetTokenExpiry(string token)
        {
            try
            {
                var handler  = new JwtSecurityTokenHandler();
                var jwtToken = handler.ReadJwtToken(token);
                return jwtToken.ValidTo;
            }
            catch
            {
                return null;
            }
        }

        // ─────────────────────────────────────────────
        // GET USER ROLE FROM TOKEN
        // ─────────────────────────────────────────────
        public string? GetRoleFromToken(string token)
        {
            try
            {
                var handler  = new JwtSecurityTokenHandler();
                var jwtToken = handler.ReadJwtToken(token);

                return jwtToken.Claims
                    .FirstOrDefault(c => c.Type == "role")?.Value;
            }
            catch
            {
                return null;
            }
        }
    }
}