// DTOs/Auth/LoginDto.cs
// Used for POST /api/auth/login
// Minimal credentials needed to authenticate a user.

using System.ComponentModel.DataAnnotations;

namespace TaskSalesManagement.API.DTOs.Auth
{
    public class LoginDto
    {
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required")]
        public string Password { get; set; } = string.Empty;

        // If true, generates a refresh token for extended sessions
        // If false, access token only (short-lived session)
        public bool RememberMe { get; set; } = false;
    }
}