// DTOs/Auth/AuthResponseDto.cs
// Returned after successful Register or Login.
// Contains the JWT access token, refresh token,
// and basic user profile data for the frontend.

namespace TaskSalesManagement.API.DTOs.Auth
{
    public class AuthResponseDto
    {
        // ─────────────────────────────────────────────
        // TOKEN DATA
        // ─────────────────────────────────────────────

        // The JWT access token - sent in Authorization header
        // Format: "Bearer <AccessToken>"
        public string AccessToken { get; set; } = string.Empty;

        // Token type - always "Bearer" for JWT
        public string TokenType { get; set; } = "Bearer";

        // When the access token expires (UTC)
        public DateTime AccessTokenExpiry { get; set; }

        // Refresh token for getting a new access token
        // without requiring the user to log in again
        public string? RefreshToken { get; set; }

        // When the refresh token expires (UTC)
        public DateTime? RefreshTokenExpiry { get; set; }

        // ─────────────────────────────────────────────
        // USER PROFILE (returned for frontend state)
        // ─────────────────────────────────────────────
        public string UserId { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public int? EmployeeId { get; set; }
    }

    /// <summary>
    /// Lightweight user profile returned by GET /api/auth/me
    /// Does not include tokens - just current user info
    /// </summary>
    public class UserProfileDto
    {
        public string UserId { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public int? EmployeeId { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? LastLoginDate { get; set; }
        public bool IsActive { get; set; }
    }
}