// Controllers/EmployeesController.cs
// Handles all HTTP requests for Employee management.
// Delegates business logic to IEmployeeService.
// Returns standardized ApiResponse<T> on every endpoint.

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskSalesManagement.API.Common;
using TaskSalesManagement.API.DTOs.Employee;
using TaskSalesManagement.API.Interfaces;

namespace TaskSalesManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    [Authorize]  // ✅ All employee endpoints require a valid JWT
    public class EmployeesController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;

        public EmployeesController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        // ─────────────────────────────────────────────────────────
        // GET: api/employees?pageNumber=1&pageSize=10
        // Returns a paginated list of all employees
        // ─────────────────────────────────────────────────────────
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<EmployeeResponseDto>>), 200)]
        public async Task<ActionResult<ApiResponse<PagedResult<EmployeeResponseDto>>>> GetAllEmployees(
            [FromQuery] PaginationParams pagination)
        {
            var result = await _employeeService.GetAllEmployeesAsync(pagination);

            return Ok(ApiResponse<PagedResult<EmployeeResponseDto>>.SuccessResponse(
                result,
                $"Retrieved {result.TotalCount} employees (Page {result.PageNumber} of {result.TotalPages})"
            ));
        }

        // ─────────────────────────────────────────────────────────
        // GET: api/employees/{id}
        // Returns a single employee by ID
        // ─────────────────────────────────────────────────────────
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<EmployeeResponseDto>), 200)]
        [ProducesResponseType(typeof(ApiResponse<EmployeeResponseDto>), 404)]
        public async Task<ActionResult<ApiResponse<EmployeeResponseDto>>> GetEmployee(int id)
        {
            var employee = await _employeeService.GetEmployeeByIdAsync(id);

            if (employee == null)
                return NotFound(ApiResponse<EmployeeResponseDto>.FailureResponse(
                    $"Employee with ID {id} was not found.", 404));

            return Ok(ApiResponse<EmployeeResponseDto>.SuccessResponse(employee));
        }

        // ─────────────────────────────────────────────────────────
        // GET: api/employees/summaries
        // Returns lightweight list for dropdowns and selectors
        // ─────────────────────────────────────────────────────────
        [HttpGet("summaries")]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<EmployeeSummaryDto>>), 200)]
        public async Task<ActionResult<ApiResponse<IEnumerable<EmployeeSummaryDto>>>> GetEmployeeSummaries()
        {
            var summaries = await _employeeService.GetEmployeeSummariesAsync();

            return Ok(ApiResponse<IEnumerable<EmployeeSummaryDto>>.SuccessResponse(
                summaries, "Employee summaries retrieved successfully"));
        }

        // ─────────────────────────────────────────────────────────
        // GET: api/employees/active
        // Returns only active (non-terminated) employees
        // ─────────────────────────────────────────────────────────
        [HttpGet("active")]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<EmployeeResponseDto>>), 200)]
        public async Task<ActionResult<ApiResponse<IEnumerable<EmployeeResponseDto>>>> GetActiveEmployees()
        {
            var employees = await _employeeService.GetActiveEmployeesAsync();

            return Ok(ApiResponse<IEnumerable<EmployeeResponseDto>>.SuccessResponse(
                employees, "Active employees retrieved successfully"));
        }

        // ─────────────────────────────────────────────────────────
        // GET: api/employees/search?term=Alice
        // Search employees by name, department, or email
        // ─────────────────────────────────────────────────────────
        [HttpGet("search")]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<EmployeeResponseDto>>), 200)]
        public async Task<ActionResult<ApiResponse<IEnumerable<EmployeeResponseDto>>>> SearchEmployees(
            [FromQuery] string term)
        {
            if (string.IsNullOrWhiteSpace(term))
                return BadRequest(ApiResponse<IEnumerable<EmployeeResponseDto>>.FailureResponse(
                    "Search term cannot be empty.", 400));

            var employees = await _employeeService.SearchEmployeesAsync(term);

            return Ok(ApiResponse<IEnumerable<EmployeeResponseDto>>.SuccessResponse(
                employees, $"Search results for '{term}'"));
        }

        // ─────────────────────────────────────────────────────────
        // POST: api/employees
        // Creates a new employee
        // ─────────────────────────────────────────────────────────
        [HttpPost]
        [Authorize(Roles = "Admin")] // ← Admin only
        public async Task<ActionResult<ApiResponse<EmployeeResponseDto>>> CreateEmployee(
            [FromBody] CreateEmployeeDto createDto)
        {
            // Validate DTO annotations ([Required], [EmailAddress], etc.)
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return BadRequest(ApiResponse<EmployeeResponseDto>.FailureResponse(
                    "Validation failed.", 400, errors));
            }

            // Business rule: Email must be unique
            if (await _employeeService.EmailExistsAsync(createDto.Email))
                return Conflict(ApiResponse<EmployeeResponseDto>.FailureResponse(
                    $"An employee with email '{createDto.Email}' already exists.", 409));

            var created = await _employeeService.CreateEmployeeAsync(createDto);

            return CreatedAtAction(
                nameof(GetEmployee),
                new { id = created.EmployeeId },
                ApiResponse<EmployeeResponseDto>.SuccessResponse(
                    created, "Employee created successfully.", 201));
        }

        // ─────────────────────────────────────────────────────────
        // PUT: api/employees/{id}
        // Updates an existing employee record
        // ─────────────────────────────────────────────────────────
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<EmployeeResponseDto>>> UpdateEmployee(
            int id, [FromBody] UpdateEmployeeDto updateDto)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return BadRequest(ApiResponse<EmployeeResponseDto>.FailureResponse(
                    "Validation failed.", 400, errors));
            }

            // Check email uniqueness - exclude current employee from check
            if (await _employeeService.EmailExistsAsync(updateDto.Email, id))
                return Conflict(ApiResponse<EmployeeResponseDto>.FailureResponse(
                    $"Email '{updateDto.Email}' is already used by another employee.", 409));

            var updated = await _employeeService.UpdateEmployeeAsync(id, updateDto);

            if (updated == null)
                return NotFound(ApiResponse<EmployeeResponseDto>.FailureResponse(
                    $"Employee with ID {id} was not found.", 404));

            return Ok(ApiResponse<EmployeeResponseDto>.SuccessResponse(
                updated, "Employee updated successfully."));
        }

        // ─────────────────────────────────────────────────────────
        // PATCH: api/employees/{id}/deactivate
        // Soft delete - marks employee as inactive
        // ─────────────────────────────────────────────────────────
        [HttpPatch("{id:int}/deactivate")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse>> DeactivateEmployee(int id)
        {
            var result = await _employeeService.DeactivateEmployeeAsync(id);

            if (!result)
                return NotFound(ApiResponse.FailureResponse(
                    $"Employee with ID {id} was not found.", 404));

            return Ok(ApiResponse.SuccessNoData(
                $"Employee ID {id} has been deactivated successfully."));
        }

        // ─────────────────────────────────────────────────────────
        // DELETE: api/employees/{id}
        // Hard delete - permanently removes employee record
        // ─────────────────────────────────────────────────────────
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse>> DeleteEmployee(int id)
        {
            var result = await _employeeService.DeleteEmployeeAsync(id);

            if (!result)
                return NotFound(ApiResponse.FailureResponse(
                    $"Employee with ID {id} was not found.", 404));

            return NoContent(); // 204 - standard response for successful DELETE
        }
    }
}