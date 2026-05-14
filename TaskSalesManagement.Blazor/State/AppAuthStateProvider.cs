// State/AppAuthStateProvider.cs
// Custom AuthenticationStateProvider for Blazor Server.
//
// This is the bridge between JWT tokens and Blazor's auth system.
// Blazor calls GetAuthenticationStateAsync() to check if the
// user is logged in and what their claims are.
//
// How it works:
//   1. Reads JWT from ProtectedLocalStorage via TokenHelper
//   2. Parses the token to extract claims (userId, name, role)
//   3. Returns AuthenticationState with those claims
//   4. All [Authorize] attributes and AuthorizeView components
//      use this state automatically
//
// NotifyAuthenticationStateChanged() is called after login/logout
// to tell Blazor to re-evaluate auth state everywhere.

using Microsoft.AspNetCore.Components.Authorization;
using System.Security.Claims;
using TaskSalesManagement.Blazor.Helpers;
using TaskSalesManagement.Blazor.Models.Auth;

namespace TaskSalesManagement.Blazor.State
{
    public class AppAuthStateProvider : AuthenticationStateProvider
    {
        private readonly TokenHelper _tokenHelper;
        private readonly AppState _appState;
        private readonly ILogger<AppAuthStateProvider> _logger;

        // Cached anonymous state - reused when not authenticated
        private static readonly AuthenticationState Anonymous =
            new(new ClaimsPrincipal(new ClaimsIdentity()));

        public AppAuthStateProvider(
            TokenHelper tokenHelper,
            AppState appState,
            ILogger<AppAuthStateProvider> logger)
        {
            _tokenHelper = tokenHelper;
            _appState = appState;
            _logger = logger;
        }

        // ─────────────────────────────────────────────
        // GET AUTHENTICATION STATE
        // Called by Blazor on every page that needs auth.
        // ─────────────────────────────────────────────
        public override async Task<AuthenticationState>
            GetAuthenticationStateAsync()
        {
            try
            {
                // 1. Get token from ProtectedLocalStorage
                var token = await _tokenHelper.GetAccessTokenAsync();

                if (string.IsNullOrEmpty(token))
                {
                    // No token found - user is anonymous
                    await ClearAppStateAsync();
                    return Anonymous;
                }

                // 2. Validate token is not expired
                var isValid = await _tokenHelper.IsTokenValidAsync();

                if (!isValid)
                {
                    // Token expired - clear and return anonymous
                    _logger.LogInformation("JWT token expired. Clearing session.");
                    await _tokenHelper.ClearTokensAsync();
                    await ClearAppStateAsync();
                    return Anonymous;
                }

                // 3. Parse claims from token
                var principal = _tokenHelper.GetClaimsPrincipal(token);

                if (principal == null)
                {
                    _logger.LogWarning("Could not parse JWT claims.");
                    await ClearAppStateAsync();
                    return Anonymous;
                }

                // 4. Load current user into AppState
                var currentUser = await _tokenHelper.GetCurrentUserAsync();
                if (currentUser != null)
                {
                    _appState.CurrentUser = currentUser;
                    _appState.NotifyStateChanged();
                }

                return new AuthenticationState(principal);
            }
            catch (Exception ex)
            {
                // Storage errors can occur during SSR pre-render
                // Return anonymous silently
                _logger.LogWarning(ex,
                    "Auth state check failed (may be pre-render). Returning anonymous.");
                return Anonymous;
            }
        }

        // ─────────────────────────────────────────────
        // NOTIFY LOGGED IN
        // Call this after successful login to update
        // auth state across all Blazor components
        // ─────────────────────────────────────────────
        public void NotifyUserLoggedIn(string token)
        {
            try
            {
                var principal = _tokenHelper.GetClaimsPrincipal(token);

                if (principal == null)
                {
                    _logger.LogWarning("NotifyUserLoggedIn: could not parse token");
                    NotifyAuthenticationStateChanged(
                        Task.FromResult(Anonymous));
                    return;
                }

                NotifyAuthenticationStateChanged(
                    Task.FromResult(new AuthenticationState(principal)));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "NotifyUserLoggedIn failed");
            }
        }

        // ─────────────────────────────────────────────
        // NOTIFY LOGGED OUT
        // Call this after logout to clear auth state
        // ─────────────────────────────────────────────
        public void NotifyUserLoggedOut()
        {
            _appState.CurrentUser = null;
            _appState.NotifyStateChanged();

            NotifyAuthenticationStateChanged(
                Task.FromResult(Anonymous));
        }

        // ─────────────────────────────────────────────
        // CLEAR APP STATE
        // Resets current user in AppState
        // ─────────────────────────────────────────────
        private Task ClearAppStateAsync()
        {
            _appState.CurrentUser = null;
            _appState.NotifyStateChanged();
            return Task.CompletedTask;
        }
    }
}