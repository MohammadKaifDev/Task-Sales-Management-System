// DTOs/Employee/UpdateEmployeeDto.cs
// Used for PUT /api/employees/{id}
// Allows updating all editable employee fields.

using System.ComponentModel.DataAnnotations;

namespace TaskSalesManagement.API.DTOs.Employee
{
    public class UpdateEmployeeDto
    {
        [Required(ErrorMessage = "Employee name is required")]
        [MaxLength(150)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [MaxLength(200)]
        [EmailAddress(ErrorMessage = "Please provide a valid email address")]
        public string Email { get; set; } = string.Empty;

        [MaxLength(20)]
        public string? Phone { get; set; }

        [Required(ErrorMessage = "Department is required")]
        [MaxLength(100)]
        public string Department { get; set; } = string.Empty;

        [MaxLength(150)]
        public string? JobTitle { get; set; }

        [RegularExpression("^(Admin|User)$",
            ErrorMessage = "Role must be either 'Admin' or 'User'")]
        public string Role { get; set; } = "User";

        [Required]
        public DateTime JoiningDate { get; set; }

        public DateTime? TerminationDate { get; set; }

        [Range(0, 9999999.99)]
        public decimal? Salary { get; set; }

        // Can activate or deactivate an employee
        public bool IsActive { get; set; } = true;
    }
}