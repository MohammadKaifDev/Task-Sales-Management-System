// Services/AuthService.cs
// Handles all authentication operations.
// Calls the backend /api/auth endpoints via HttpService.
// After login: saves tokens, notifies AppAuthStateProvider,
//              updates AppState with current user.
// After logout: clears tokens, notifies auth state provider.

using TaskSalesManagement.Blazor.Helpers;
using TaskSalesManagement.Blazor.Models.Auth;
using TaskSalesManagement.Blazor.Models.Common;
using TaskSalesManagement.Blazor.Services.Interfaces;
using TaskSalesManagement.Blazor.State;

namespace TaskSalesManagement.Blazor.Services
{
    public class AuthService : IAuthService
    {
        private readonly HttpService _http;
        private readonly TokenHelper _tokenHelper;
        private readonly AppAuthStateProvider _authStateProvider;
        private readonly AppState _appState;
        private readonly ILogger<AuthService> _logger;

        public AuthService(
            HttpService http,
            TokenHelper tokenHelper,
            AppAuthStateProvider authStateProvider,
            AppState appState,
            ILogger<AuthService> logger)
        {
            _http = http;
            _tokenHelper = tokenHelper;
            _authStateProvider = authStateProvider;
            _appState = appState;
            _logger = logger;
        }

        // ─────────────────────────────────────────────
        // LOGIN
        // POST /api/auth/login
        // ─────────────────────────────────────────────
        public async Task<ApiResponse<AuthResponse>> LoginAsync(LoginRequest request)
        {
            try
            {
                // Use anonymous (no auth header) because user is logging in
                var response = await _http.PostAnonymousAsync<AuthResponse>(
                    "auth/login", request);

                if (response.Success && response.Data != null)
                {
                    // 1. Save tokens to ProtectedLocalStorage
                    await _tokenHelper.SaveTokensAsync(response.Data);

                    // 2. Update AppState with current user
                    _appState.CurrentUser = new CurrentUser
                    {
                        UserId = response.Data.UserId,
                        FullName = response.Data.FullName,
                        Email = response.Data.Email,
                        Role = response.Data.Role,
                        EmployeeId = response.Data.EmployeeId
                    };

                    // 3. Notify Blazor auth system - updates all
                    //    [Authorize] checks and AuthorizeView components
                    _authStateProvider.NotifyUserLoggedIn(
                        response.Data.AccessToken);

                    _logger.LogInformation(
                        "User logged in: {Email}, Role: {Role}",
                        response.Data.Email,
                        response.Data.Role);
                }

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Login failed for {Email}", request.Email);

                return new ApiResponse<AuthResponse>
                {
                    Success = false,
                    Message = "Login failed. Please try again.",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        // ─────────────────────────────────────────────
        // LOGOUT
        // POST /api/auth/logout
        // ─────────────────────────────────────────────
        public async Task LogoutAsync()
        {
            try
            {
                // Notify the API to invalidate the refresh token
                // (fire and forget - don't block UI on API error)
                _ = _http.PostAsync<object>("auth/logout", null);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "API logout call failed");
            }
            finally
            {
                // Always clear local tokens regardless of API response
                await _tokenHelper.ClearTokensAsync();

                // Notify Blazor auth system
                _authStateProvider.NotifyUserLoggedOut();

                _logger.LogInformation("User logged out");
            }
        }

        // ─────────────────────────────────────────────
        // IS AUTHENTICATED
        // ─────────────────────────────────────────────
        public async Task<bool> IsAuthenticatedAsync()
        {
            return await _tokenHelper.IsTokenValidAsync();
        }

        // ─────────────────────────────────────────────
        // GET CURRENT USER
        // ─────────────────────────────────────────────
        public async Task<CurrentUser?> GetCurrentUserAsync()
        {
            return await _tokenHelper.GetCurrentUserAsync();
        }

        // ─────────────────────────────────────────────
        // REFRESH TOKEN
        // POST /api/auth/refresh-token
        // ─────────────────────────────────────────────
        public async Task<bool> RefreshTokenAsync()
        {
            try
            {
                var accessToken = await _tokenHelper.GetAccessTokenAsync();
                var refreshToken = await _tokenHelper.GetRefreshTokenAsync();

                if (string.IsNullOrEmpty(accessToken) ||
                    string.IsNullOrEmpty(refreshToken))
                    return false;

                var request = new RefreshTokenRequest
                {
                    AccessToken = accessToken,
                    RefreshToken = refreshToken
                };

                var response = await _http.PostAnonymousAsync<AuthResponse>(
                    "auth/refresh-token", request);

                if (response.Success && response.Data != null)
                {
                    await _tokenHelper.SaveTokensAsync(response.Data);
                    _authStateProvider.NotifyUserLoggedIn(
                        response.Data.AccessToken);
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Token refresh failed");
                return false;
            }
        }
        public async Task<ApiResponse<AuthResponse>> RegisterAsync(
    RegisterRequest request)
        {
            try
            {
                return await _http.PostAnonymousAsync<AuthResponse>(
                    "auth/register", request);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "RegisterAsync failed");
                return new ApiResponse<AuthResponse>
                {
                    Success = false,
                    Message = "Registration failed. Please try again."
                };
            }
        }
    }
}