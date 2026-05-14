// DTOs/Auth/RegisterDto.cs
// Used for POST /api/auth/register
// Captures all information needed to create a new user account.

using System.ComponentModel.DataAnnotations;

namespace TaskSalesManagement.API.DTOs.Auth
{
    public class RegisterDto
    {
        // Display name shown in the UI
        [Required(ErrorMessage = "Full name is required")]
        [MaxLength(150, ErrorMessage = "Full name cannot exceed 150 characters")]
        public string FullName { get; set; } = string.Empty;

        // Used as the login username (must be unique)
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [MaxLength(200)]
        public string Email { get; set; } = string.Empty;

        // Password requirements enforced by Identity configuration in Program.cs
        [Required(ErrorMessage = "Password is required")]
        [MinLength(8, ErrorMessage = "Password must be at least 8 characters")]
        public string Password { get; set; } = string.Empty;

        // Must match Password - validated in AuthService
        [Required(ErrorMessage = "Confirm password is required")]
        [Compare("Password", ErrorMessage = "Passwords do not match")]
        public string ConfirmPassword { get; set; } = string.Empty;

        // Role assignment - only Admins can create other Admins
        // Validated in AuthService against the requesting user's role
        [RegularExpression("^(Admin|User)$",
            ErrorMessage = "Role must be either 'Admin' or 'User'")]
        public string Role { get; set; } = "User";

        // Optional: Link this auth user to an existing Employee record
        public int? EmployeeId { get; set; }
    }
}