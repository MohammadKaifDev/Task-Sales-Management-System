// Controllers/TasksController.cs
// FIXED: Updated using directive to match new DTOs/Task subfolder namespace
// FIXED: Now returns ApiResponse<T> consistently like EmployeesController
// FIXED: Null checks now use 'is null' pattern (resolves CS0019 operator == errors)

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskSalesManagement.API.Common;
using TaskSalesManagement.API.DTOs.Task; // ✅ FIXED - was DTOs, now DTOs.Task
using TaskSalesManagement.API.Interfaces;

namespace TaskSalesManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    [Authorize]  // ✅ All task endpoints require a valid JWT
    public class TasksController : ControllerBase
    {
        private readonly ITaskService _taskService;

        public TasksController(ITaskService taskService)
        {
            _taskService = taskService;
        }

        // ─────────────────────────────────────────────────────────
        // GET: api/tasks?pageNumber=1&pageSize=10
        // Returns paginated list of all tasks
        // ─────────────────────────────────────────────────────────
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<TaskResponseDto>>), 200)]
        [HttpGet]
        public async Task<ActionResult<ApiResponse<PagedResult<TaskResponseDto>>>> GetAllTasks(
    [FromQuery] PaginationParams pagination)
        {
            var userRole = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;
            var employeeIdClaim = User.FindFirst("EmployeeId")?.Value;

            int? employeeId = null;

            if (!string.IsNullOrEmpty(employeeIdClaim))
                employeeId = int.Parse(employeeIdClaim);

            var result = await _taskService.GetAllTasksAsync(
                pagination,
                userRole,
                employeeId
            );

            return Ok(ApiResponse<PagedResult<TaskResponseDto>>.SuccessResponse(
                result,
                $"Retrieved {result.TotalCount} tasks"
            ));
        }

        // ─────────────────────────────────────────────────────────
        // GET: api/tasks/{id}
        // Returns a single task by ID
        // ─────────────────────────────────────────────────────────
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<TaskResponseDto>), 200)]
        [ProducesResponseType(typeof(ApiResponse<TaskResponseDto>), 404)]
        public async Task<ActionResult<ApiResponse<TaskResponseDto>>> GetTask(int id)
        {
            var task = await _taskService.GetTaskByIdAsync(id);

            // ✅ FIXED: Use 'is null' pattern instead of == null
            if (task is null)
                return NotFound(ApiResponse<TaskResponseDto>.FailureResponse(
                    $"Task with ID {id} was not found.", 404));

            return Ok(ApiResponse<TaskResponseDto>.SuccessResponse(task));
        }

        // ─────────────────────────────────────────────────────────
        // GET: api/tasks/by-employee/{employeeId}
        // Returns all tasks assigned to a specific employee
        // ─────────────────────────────────────────────────────────
        [HttpGet("by-employee/{employeeId:int}")]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<TaskResponseDto>>), 200)]
        public async Task<ActionResult<ApiResponse<IEnumerable<TaskResponseDto>>>> GetTasksByEmployee(
            int employeeId)
        {
            var tasks = await _taskService.GetTasksByEmployeeAsync(employeeId);

            return Ok(ApiResponse<IEnumerable<TaskResponseDto>>.SuccessResponse(
                tasks, $"Tasks for Employee ID {employeeId} retrieved successfully."));
        }

        // ─────────────────────────────────────────────────────────
        // GET: api/tasks/by-status/{status}
        // Returns tasks filtered by status (Pending, In Progress, Completed)
        // ─────────────────────────────────────────────────────────
        [HttpGet("by-status/{status}")]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<TaskResponseDto>>), 200)]
        public async Task<ActionResult<ApiResponse<IEnumerable<TaskResponseDto>>>> GetTasksByStatus(
            string status)
        {
            // Validate allowed status values
            var allowedStatuses = new[] { "Pending", "In Progress", "Completed" };
            if (!allowedStatuses.Contains(status, StringComparer.OrdinalIgnoreCase))
                return BadRequest(ApiResponse<IEnumerable<TaskResponseDto>>.FailureResponse(
                    "Status must be: Pending, In Progress, or Completed.", 400));

            var tasks = await _taskService.GetTasksByStatusAsync(status);

            return Ok(ApiResponse<IEnumerable<TaskResponseDto>>.SuccessResponse(
                tasks, $"Tasks with status '{status}' retrieved successfully."));
        }

        // ─────────────────────────────────────────────────────────
        // POST: api/tasks
        // Creates a new task
        // ─────────────────────────────────────────────────────────
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<TaskResponseDto>), 201)]
        [ProducesResponseType(typeof(ApiResponse<TaskResponseDto>), 400)]
        public async Task<ActionResult<ApiResponse<TaskResponseDto>>> CreateTask(
            [FromBody] CreateTaskDto createTaskDto)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return BadRequest(ApiResponse<TaskResponseDto>.FailureResponse(
                    "Validation failed.", 400, errors));
            }

            var createdTask = await _taskService.CreateTaskAsync(createTaskDto);

            return CreatedAtAction(
                nameof(GetTask),
                new { id = createdTask.TaskId },
                ApiResponse<TaskResponseDto>.SuccessResponse(
                    createdTask, "Task created successfully.", 201));
        }

        // ─────────────────────────────────────────────────────────
        // PUT: api/tasks/{id}
        // Updates all fields of an existing task
        // ─────────────────────────────────────────────────────────
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<TaskResponseDto>), 200)]
        [ProducesResponseType(typeof(ApiResponse<TaskResponseDto>), 404)]
        public async Task<ActionResult<ApiResponse<TaskResponseDto>>> UpdateTask(
            int id, [FromBody] UpdateTaskDto updateTaskDto)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return BadRequest(ApiResponse<TaskResponseDto>.FailureResponse(
                    "Validation failed.", 400, errors));
            }

            var updatedTask = await _taskService.UpdateTaskAsync(id, updateTaskDto);

            // ✅ FIXED: Use 'is null' pattern instead of == null
            if (updatedTask is null)
                return NotFound(ApiResponse<TaskResponseDto>.FailureResponse(
                    $"Task with ID {id} was not found.", 404));

            return Ok(ApiResponse<TaskResponseDto>.SuccessResponse(
                updatedTask, "Task updated successfully."));
        }

        // ─────────────────────────────────────────────────────────
        // PATCH: api/tasks/{id}/status
        // Updates only the status of a task
        // ─────────────────────────────────────────────────────────
        [HttpPatch("{id:int}/status")]
        [ProducesResponseType(typeof(ApiResponse<TaskResponseDto>), 200)]
        [ProducesResponseType(typeof(ApiResponse<TaskResponseDto>), 404)]
        public async Task<ActionResult<ApiResponse<TaskResponseDto>>> UpdateTaskStatus(
            int id, [FromBody] UpdateTaskStatusDto statusDto)
        {
            var allowedStatuses = new[] { "Pending", "In Progress", "Completed" };
            if (!allowedStatuses.Contains(statusDto.Status, StringComparer.OrdinalIgnoreCase))
                return BadRequest(ApiResponse<TaskResponseDto>.FailureResponse(
                    "Status must be: Pending, In Progress, or Completed.", 400));

            var updatedTask = await _taskService.UpdateTaskStatusAsync(id, statusDto.Status);

            if (updatedTask is null)
                return NotFound(ApiResponse<TaskResponseDto>.FailureResponse(
                    $"Task with ID {id} was not found.", 404));

            return Ok(ApiResponse<TaskResponseDto>.SuccessResponse(
                updatedTask, $"Task status updated to '{statusDto.Status}'."));
        }

        // ─────────────────────────────────────────────────────────
        // DELETE: api/tasks/{id}
        // Permanently removes a task
        // ─────────────────────────────────────────────────────────
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")] // ← Only Admins can delete tasks
        public async Task<ActionResult<ApiResponse>> DeleteTask(int id)
        {
            var result = await _taskService.DeleteTaskAsync(id);

            if (!result)
                return NotFound(ApiResponse.FailureResponse(
                    $"Task with ID {id} was not found.", 404));

            return NoContent(); // 204 - standard for successful DELETE
        }
    }
}