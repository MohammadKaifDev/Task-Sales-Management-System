// Services/Interfaces/IEmployeeService.cs
// Contract for all Employee API operations.

using TaskSalesManagement.Blazor.Models.Common;
using TaskSalesManagement.Blazor.Models.Employees;

namespace TaskSalesManagement.Blazor.Services.Interfaces
{
    public interface IEmployeeService
    {
        // GET /api/employees
        Task<ApiResponse<PagedResult<EmployeeResponse>>> GetEmployeesAsync(
            int pageNumber = 1,
            int pageSize = 20,
            string? search = null);

        // GET /api/employees/summaries (for dropdowns)
        Task<ApiResponse<List<EmployeeSummary>>> GetEmployeeSummariesAsync();

        // GET /api/employees/{id}
        Task<ApiResponse<EmployeeResponse>> GetEmployeeByIdAsync(int employeeId);

        // POST /api/employees
        Task<ApiResponse<EmployeeResponse>> CreateEmployeeAsync(
            CreateEmployeeRequest request);

        // PUT /api/employees/{id}
        Task<ApiResponse<EmployeeResponse>> UpdateEmployeeAsync(
            int employeeId, UpdateEmployeeRequest request);

        // PATCH /api/employees/{id}/deactivate
        Task<ApiResponse<object>> DeactivateEmployeeAsync(int employeeId);

        // DELETE /api/employees/{id}
        Task<ApiResponse<object>> DeleteEmployeeAsync(int employeeId);
    }
}