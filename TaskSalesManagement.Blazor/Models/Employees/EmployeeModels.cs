// Models/Employees/EmployeeModels.cs
// DTOs for Employee module - match backend Employee DTOs exactly.

using System.ComponentModel.DataAnnotations;

namespace TaskSalesManagement.Blazor.Models.Employees
{
    // ── EMPLOYEE RESPONSE (from API) ──────────────────────────
    public class EmployeeResponse
    {
        public int EmployeeId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public DateTime JoiningDate { get; set; }
        public bool IsActive { get; set; }
    }

    // ── EMPLOYEE SUMMARY (for dropdowns) ─────────────────────
    public class EmployeeSummary
    {
        public int EmployeeId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
    }

    // ── CREATE EMPLOYEE ───────────────────────────────────────
    public class CreateEmployeeRequest
    {
        [Required(ErrorMessage = "Name is required")]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Department is required")]
        public string Department { get; set; } = string.Empty;

        [Required(ErrorMessage = "Role is required")]
        public string Role { get; set; } = string.Empty;

        [Required(ErrorMessage = "Joining date is required")]
        public DateTime JoiningDate { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "Password is required")]
        [MinLength(8, ErrorMessage = "Minimum 8 characters")]
        public string Password { get; set; } = string.Empty;
    }

    // ── UPDATE EMPLOYEE ───────────────────────────────────────
    public class UpdateEmployeeRequest
    {
        [Required(ErrorMessage = "Name is required")]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Department is required")]
        public string Department { get; set; } = string.Empty;

        [Required(ErrorMessage = "Role is required")]
        public string Role { get; set; } = string.Empty;

        [Required(ErrorMessage = "Joining date is required")]
        public DateTime JoiningDate { get; set; }
    }

    // ── DEPARTMENT OPTIONS ────────────────────────────────────
    public static class Departments
    {
        public static List<string> All => new()
        {
            "IT", "Sales", "HR", "Finance",
            "Marketing", "Operations", "Management"
        };
    }
}