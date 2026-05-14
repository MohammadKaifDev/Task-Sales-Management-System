// DTOs/Employee/CreateEmployeeDto.cs
// This DTO is used when creating a new employee via POST /api/employees
// Only contains fields that the client should provide on creation.
// Fields like EmployeeId and CreatedDate are set by the server.

using System.ComponentModel.DataAnnotations;

namespace TaskSalesManagement.API.DTOs.Employee
{
    public class CreateEmployeeDto
    {
        [Required(ErrorMessage = "Employee name is required")]
        [MaxLength(150, ErrorMessage = "Name cannot exceed 150 characters")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [MaxLength(200)]
        [EmailAddress(ErrorMessage = "Please provide a valid email address")]
        public string Email { get; set; } = string.Empty;

        // ── NEW: Password for Identity login ──────────────
        [Required(ErrorMessage = "Password is required")]
        [MinLength(8, ErrorMessage = "Password must be at least 8 characters")]
        public string Password { get; set; } = string.Empty;

        [MaxLength(20, ErrorMessage = "Phone cannot exceed 20 characters")]
        public string? Phone { get; set; }

        [Required(ErrorMessage = "Department is required")]
        [MaxLength(100)]
        public string Department { get; set; } = string.Empty;

        [MaxLength(150)]
        public string? JobTitle { get; set; }

        // Role validation - must be Admin or User
        [RegularExpression("^(Admin|User)$",
            ErrorMessage = "Role must be either 'Admin' or 'User'")]
        public string Role { get; set; } = "User";

        [Required(ErrorMessage = "Joining date is required")]
        public DateTime JoiningDate { get; set; } = DateTime.UtcNow;

        [Range(0, 9999999.99, ErrorMessage = "Salary must be a positive value")]
        public decimal? Salary { get; set; }
    }
}