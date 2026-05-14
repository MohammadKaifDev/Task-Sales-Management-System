// DTOs/Auth/RefreshTokenDto.cs
// Used for POST /api/auth/refresh-token
// Client sends both tokens - we validate the refresh token
// and issue a brand new access token + refresh token pair.

using System.ComponentModel.DataAnnotations;

namespace TaskSalesManagement.API.DTOs.Auth
{
    public class RefreshTokenDto
    {
        // The expired (or nearly expired) access token
        [Required(ErrorMessage = "Access token is required")]
        public string AccessToken { get; set; } = string.Empty;

        // The valid refresh token stored client-side
        [Required(ErrorMessage = "Refresh token is required")]
        public string RefreshToken { get; set; } = string.Empty;
    }
}