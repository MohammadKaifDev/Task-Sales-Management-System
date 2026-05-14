// Services/Interfaces/IAuthService.cs
// Contract for authentication operations.

using TaskSalesManagement.Blazor.Models.Auth;
using TaskSalesManagement.Blazor.Models.Common;

namespace TaskSalesManagement.Blazor.Services.Interfaces
{
    public interface IAuthService
    {
        // Login and receive JWT token
        Task<ApiResponse<AuthResponse>> LoginAsync(LoginRequest request);

        // Logout — clears token from storage and notifies API
        Task LogoutAsync();

        // Check if user is currently authenticated
        Task<bool> IsAuthenticatedAsync();

        // Get current user from storage
        Task<CurrentUser?> GetCurrentUserAsync();

        // Refresh access token using refresh token
        Task<bool> RefreshTokenAsync();

        Task<ApiResponse<AuthResponse>> RegisterAsync(RegisterRequest request);
    }
}