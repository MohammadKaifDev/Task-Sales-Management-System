// Interfaces/IAuthService.cs
// Contract for all authentication and user management operations.

using TaskSalesManagement.API.DTOs.Auth;

namespace TaskSalesManagement.API.Interfaces
{
    public interface IAuthService
    {
        /// <summary>Register a new user account</summary>
        Task<(bool Success, string Message, AuthResponseDto? Data)>
            RegisterAsync(RegisterDto registerDto);

        /// <summary>Authenticate a user and return JWT tokens</summary>
        Task<(bool Success, string Message, AuthResponseDto? Data)>
            LoginAsync(LoginDto loginDto);

        /// <summary>Issue new token pair using a valid refresh token</summary>
        Task<(bool Success, string Message, AuthResponseDto? Data)>
            RefreshTokenAsync(RefreshTokenDto refreshTokenDto);

        /// <summary>Invalidate the user's refresh token (logout)</summary>
        Task<(bool Success, string Message)>
            LogoutAsync(string userId);

        /// <summary>Get the profile of the currently authenticated user</summary>
        Task<UserProfileDto?> GetUserProfileAsync(string userId);

        /// <summary>Check if an email is already registered</summary>
        Task<bool> EmailExistsAsync(string email);
    }
}