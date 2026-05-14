// Services/TaskService.cs
// Calls backend /api/tasks endpoints via HttpService.

using TaskSalesManagement.Blazor.Helpers;
using TaskSalesManagement.Blazor.Models.Common;
using TaskSalesManagement.Blazor.Models.Tasks;
using TaskSalesManagement.Blazor.Services.Interfaces;

namespace TaskSalesManagement.Blazor.Services
{
    public class TaskService : ITaskService
    {
        private readonly HttpService _http;
        private readonly ILogger<TaskService> _logger;

        public TaskService(
            HttpService http,
            ILogger<TaskService> logger)
        {
            _http = http;
            _logger = logger;
        }

        // ─────────────────────────────────────────────
        // GET ALL TASKS (paginated + filtered)
        // GET /api/tasks?pageNumber=1&pageSize=20
        // ─────────────────────────────────────────────
        public async Task<ApiResponse<PagedResult<TaskResponse>>>
            GetTasksAsync(
                int pageNumber = 1,
                int pageSize = 20,
                string? status = null,
                int? employeeId = null)
        {
            try
            {
                var url = $"tasks?pageNumber={pageNumber}&pageSize={pageSize}";

                if (!string.IsNullOrEmpty(status))
                    url += $"&status={status}";

                if (employeeId.HasValue)
                    url += $"&employeeId={employeeId.Value}";

                return await _http.GetAsync<PagedResult<TaskResponse>>(url);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetTasksAsync failed");
                return new ApiResponse<PagedResult<TaskResponse>>
                {
                    Success = false,
                    Message = "Failed to load tasks."
                };
            }
        }

        // ─────────────────────────────────────────────
        // GET SINGLE TASK
        // GET /api/tasks/{id}
        // ─────────────────────────────────────────────
        public async Task<ApiResponse<TaskResponse>> GetTaskByIdAsync(int taskId)
        {
            try
            {
                return await _http.GetAsync<TaskResponse>($"tasks/{taskId}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetTaskByIdAsync failed for {Id}", taskId);
                return new ApiResponse<TaskResponse>
                {
                    Success = false,
                    Message = "Failed to load task."
                };
            }
        }

        // ─────────────────────────────────────────────
        // CREATE TASK
        // POST /api/tasks
        // ─────────────────────────────────────────────
        public async Task<ApiResponse<TaskResponse>> CreateTaskAsync(
            CreateTaskRequest request)
        {
            try
            {
                return await _http.PostAsync<TaskResponse>("tasks", request);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "CreateTaskAsync failed");
                return new ApiResponse<TaskResponse>
                {
                    Success = false,
                    Message = "Failed to create task."
                };
            }
        }

        // ─────────────────────────────────────────────
        // UPDATE TASK
        // PUT /api/tasks/{id}
        // ─────────────────────────────────────────────
        public async Task<ApiResponse<TaskResponse>> UpdateTaskAsync(
            int taskId, UpdateTaskRequest request)
        {
            try
            {
                return await _http.PutAsync<TaskResponse>(
                    $"tasks/{taskId}", request);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "UpdateTaskAsync failed for {Id}", taskId);
                return new ApiResponse<TaskResponse>
                {
                    Success = false,
                    Message = "Failed to update task."
                };
            }
        }

        // ─────────────────────────────────────────────
        // UPDATE STATUS ONLY
        // PATCH /api/tasks/{id}/status
        // ─────────────────────────────────────────────
        public async Task<ApiResponse<object>> UpdateTaskStatusAsync(
            int taskId, string status)
        {
            try
            {
                return await _http.PatchAsync(
                    $"tasks/{taskId}/status",
                    new UpdateTaskStatusRequest { Status = status });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "UpdateTaskStatusAsync failed for {Id}", taskId);
                return new ApiResponse<object>
                {
                    Success = false,
                    Message = "Failed to update task status."
                };
            }
        }

        // ─────────────────────────────────────────────
        // DELETE TASK
        // DELETE /api/tasks/{id}
        // ─────────────────────────────────────────────
        public async Task<ApiResponse<object>> DeleteTaskAsync(int taskId)
        {
            try
            {
                return await _http.DeleteAsync($"tasks/{taskId}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "DeleteTaskAsync failed for {Id}", taskId);
                return new ApiResponse<object>
                {
                    Success = false,
                    Message = "Failed to delete task."
                };
            }
        }
    }
}