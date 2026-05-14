// Services/Interfaces/ITaskService.cs
// Contract for all Task API operations.

using TaskSalesManagement.Blazor.Models.Common;
using TaskSalesManagement.Blazor.Models.Tasks;

namespace TaskSalesManagement.Blazor.Services.Interfaces
{
    public interface ITaskService
    {
        // GET /api/tasks?pageNumber=1&pageSize=20
        Task<ApiResponse<PagedResult<TaskResponse>>> GetTasksAsync(
            int pageNumber = 1,
            int pageSize = 20,
            string? status = null,
            int? employeeId = null);

        // GET /api/tasks/{id}
        Task<ApiResponse<TaskResponse>> GetTaskByIdAsync(int taskId);

        // POST /api/tasks
        Task<ApiResponse<TaskResponse>> CreateTaskAsync(
            CreateTaskRequest request);

        // PUT /api/tasks/{id}
        Task<ApiResponse<TaskResponse>> UpdateTaskAsync(
            int taskId, UpdateTaskRequest request);

        // PATCH /api/tasks/{id}/status
        Task<ApiResponse<object>> UpdateTaskStatusAsync(
            int taskId, string status);

        // DELETE /api/tasks/{id}
        Task<ApiResponse<object>> DeleteTaskAsync(int taskId);
    }
}