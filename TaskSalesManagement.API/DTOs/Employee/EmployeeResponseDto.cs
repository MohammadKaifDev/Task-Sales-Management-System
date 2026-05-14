// DTOs/Employee/EmployeeResponseDto.cs
// This DTO is returned in GET responses.
// It controls exactly what data is exposed to the client.
// Notice: we never return sensitive data like passwords here.

namespace TaskSalesManagement.API.DTOs.Employee
{
    public class EmployeeResponseDto
    {
        public int EmployeeId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string Department { get; set; } = string.Empty;
        public string? JobTitle { get; set; }
        public string Role { get; set; } = string.Empty;
        public DateTime JoiningDate { get; set; }
        public DateTime? TerminationDate { get; set; }
        public decimal? Salary { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? LastModifiedDate { get; set; }

        // Computed display property - calculated from JoiningDate
        public string YearsOfService =>
            $"{(DateTime.UtcNow - JoiningDate).Days / 365} year(s)";

        // Summary of assigned tasks (populated optionally)
        public int TotalTasksAssigned { get; set; }
    }

    /// <summary>
    /// Lightweight DTO used in dropdown lists and task assignment
    /// No sensitive data - just enough for display
    /// </summary>
    public class EmployeeSummaryDto
    {
        public int EmployeeId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public string? JobTitle { get; set; }
        public bool IsActive { get; set; }
    }
}