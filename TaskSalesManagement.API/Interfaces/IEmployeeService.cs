// Interfaces/IEmployeeService.cs
// The interface defines the contract for all Employee operations.
// The Controller depends on this interface, NOT the concrete service.
// This makes the code testable and follows the Dependency Inversion principle.

using TaskSalesManagement.API.Common;
using TaskSalesManagement.API.DTOs.Employee;

namespace TaskSalesManagement.API.Interfaces
{
    public interface IEmployeeService
    {
        // ─────────────────────────────────────────────
        // READ OPERATIONS
        // ─────────────────────────────────────────────

        /// <summary>Get all employees with pagination support</summary>
        Task<PagedResult<EmployeeResponseDto>> GetAllEmployeesAsync(PaginationParams pagination);

        /// <summary>Get a single employee by their ID</summary>
        Task<EmployeeResponseDto?> GetEmployeeByIdAsync(int id);

        /// <summary>Get lightweight list for dropdowns (e.g., task assignment)</summary>
        Task<IEnumerable<EmployeeSummaryDto>> GetEmployeeSummariesAsync();

        /// <summary>Get all active employees only</summary>
        Task<IEnumerable<EmployeeResponseDto>> GetActiveEmployeesAsync();

        /// <summary>Search employees by name or department</summary>
        Task<IEnumerable<EmployeeResponseDto>> SearchEmployeesAsync(string searchTerm);

        // ─────────────────────────────────────────────
        // WRITE OPERATIONS
        // ─────────────────────────────────────────────

        /// <summary>Create a new employee record</summary>
        Task<EmployeeResponseDto> CreateEmployeeAsync(CreateEmployeeDto createDto);

        /// <summary>Update an existing employee's information</summary>
        Task<EmployeeResponseDto?> UpdateEmployeeAsync(int id, UpdateEmployeeDto updateDto);

        /// <summary>Soft delete - marks employee as inactive instead of removing</summary>
        Task<bool> DeactivateEmployeeAsync(int id);

        /// <summary>Hard delete - permanently removes employee record</summary>
        Task<bool> DeleteEmployeeAsync(int id);

        // ─────────────────────────────────────────────
        // VALIDATION / UTILITY
        // ─────────────────────────────────────────────

        /// <summary>Check if an email already exists (for uniqueness validation)</summary>
        Task<bool> EmailExistsAsync(string email, int? excludeEmployeeId = null);
    }
}