// Services/EmployeeService.cs
// Calls backend /api/employees endpoints via HttpService.

using TaskSalesManagement.Blazor.Helpers;
using TaskSalesManagement.Blazor.Models.Common;
using TaskSalesManagement.Blazor.Models.Employees;
using TaskSalesManagement.Blazor.Services.Interfaces;

namespace TaskSalesManagement.Blazor.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly HttpService _http;
        private readonly ILogger<EmployeeService> _logger;

        public EmployeeService(
            HttpService http,
            ILogger<EmployeeService> logger)
        {
            _http = http;
            _logger = logger;
        }

        // ─────────────────────────────────────────────
        // GET ALL EMPLOYEES
        // GET /api/employees?pageNumber=1&pageSize=20
        // ─────────────────────────────────────────────
        public async Task<ApiResponse<PagedResult<EmployeeResponse>>>
            GetEmployeesAsync(
                int pageNumber = 1,
                int pageSize = 20,
                string? search = null)
        {
            try
            {
                var url = $"employees?pageNumber={pageNumber}" +
                          $"&pageSize={pageSize}";

                if (!string.IsNullOrEmpty(search))
                    url += $"&search={Uri.EscapeDataString(search)}";

                return await _http
                    .GetAsync<PagedResult<EmployeeResponse>>(url);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetEmployeesAsync failed");
                return new ApiResponse<PagedResult<EmployeeResponse>>
                {
                    Success = false,
                    Message = "Failed to load employees."
                };
            }
        }

        // ─────────────────────────────────────────────
        // GET EMPLOYEE SUMMARIES (dropdown list)
        // GET /api/employees/summaries
        // ─────────────────────────────────────────────
        public async Task<ApiResponse<List<EmployeeSummary>>>
            GetEmployeeSummariesAsync()
        {
            try
            {
                return await _http
                    .GetAsync<List<EmployeeSummary>>("employees/summaries");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetEmployeeSummariesAsync failed");
                return new ApiResponse<List<EmployeeSummary>>
                {
                    Success = false,
                    Message = "Failed to load employee list."
                };
            }
        }

        // ─────────────────────────────────────────────
        // GET SINGLE EMPLOYEE
        // GET /api/employees/{id}
        // ─────────────────────────────────────────────
        public async Task<ApiResponse<EmployeeResponse>>
            GetEmployeeByIdAsync(int employeeId)
        {
            try
            {
                return await _http
                    .GetAsync<EmployeeResponse>($"employees/{employeeId}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetEmployeeByIdAsync failed");
                return new ApiResponse<EmployeeResponse>
                {
                    Success = false,
                    Message = "Failed to load employee."
                };
            }
        }

        // ─────────────────────────────────────────────
        // CREATE EMPLOYEE
        // POST /api/employees
        // ─────────────────────────────────────────────
        public async Task<ApiResponse<EmployeeResponse>> CreateEmployeeAsync(
            CreateEmployeeRequest request)
        {
            try
            {
                return await _http
                    .PostAsync<EmployeeResponse>("employees", request);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "CreateEmployeeAsync failed");
                return new ApiResponse<EmployeeResponse>
                {
                    Success = false,
                    Message = "Failed to create employee."
                };
            }
        }

        // ─────────────────────────────────────────────
        // UPDATE EMPLOYEE
        // PUT /api/employees/{id}
        // ─────────────────────────────────────────────
        public async Task<ApiResponse<EmployeeResponse>> UpdateEmployeeAsync(
            int employeeId, UpdateEmployeeRequest request)
        {
            try
            {
                return await _http.PutAsync<EmployeeResponse>(
                    $"employees/{employeeId}", request);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "UpdateEmployeeAsync failed");
                return new ApiResponse<EmployeeResponse>
                {
                    Success = false,
                    Message = "Failed to update employee."
                };
            }
        }

        // ─────────────────────────────────────────────
        // DEACTIVATE EMPLOYEE
        // PATCH /api/employees/{id}/deactivate
        // ─────────────────────────────────────────────
        public async Task<ApiResponse<object>> DeactivateEmployeeAsync(
            int employeeId)
        {
            try
            {
                return await _http.PatchAsync(
                    $"employees/{employeeId}/deactivate");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "DeactivateEmployeeAsync failed");
                return new ApiResponse<object>
                {
                    Success = false,
                    Message = "Failed to deactivate employee."
                };
            }
        }

        // ─────────────────────────────────────────────
        // DELETE EMPLOYEE
        // DELETE /api/employees/{id}
        // ─────────────────────────────────────────────
        public async Task<ApiResponse<object>> DeleteEmployeeAsync(
            int employeeId)
        {
            try
            {
                return await _http.DeleteAsync($"employees/{employeeId}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "DeleteEmployeeAsync failed");
                return new ApiResponse<object>
                {
                    Success = false,
                    Message = "Failed to delete employee."
                };
            }
        }
    }
}