// Interfaces/ITaskService.cs
// FIXED: Updated using directive to match new DTOs/Task subfolder namespace

using TaskSalesManagement.API.Common;
using TaskSalesManagement.API.DTOs.Task; // ✅ FIXED - was DTOs, now DTOs.Task

namespace TaskSalesManagement.API.Interfaces
{
    public interface ITaskService
    {
        // Get all tasks with pagination
        Task<PagedResult<TaskResponseDto>> GetAllTasksAsync( PaginationParams pagination, string? userRole,int? employeeId);

        // Get a single task by ID
        Task<TaskResponseDto?> GetTaskByIdAsync(int id);

        // Get tasks assigned to a specific employee
        Task<IEnumerable<TaskResponseDto>> GetTasksByEmployeeAsync(int employeeId);

        // Get tasks filtered by status
        Task<IEnumerable<TaskResponseDto>> GetTasksByStatusAsync(string status);

        // Create a new task
        Task<TaskResponseDto> CreateTaskAsync(CreateTaskDto createTaskDto);

        // Update an existing task
        Task<TaskResponseDto?> UpdateTaskAsync(int id, UpdateTaskDto updateTaskDto);

        // Delete a task
        Task<bool> DeleteTaskAsync(int id);

        // Update only the status of a task
        Task<TaskResponseDto?> UpdateTaskStatusAsync(int id, string status);
    }
}