// Services/TaskService.cs
// FIXED: Updated using directive to match new DTOs/Task subfolder namespace
// FIXED: Updated to use ApiResponse pattern and added new interface methods

using Microsoft.EntityFrameworkCore;
using TaskSalesManagement.API.Common;
using TaskSalesManagement.API.Data;
using TaskSalesManagement.API.DTOs.Task; // ✅ FIXED - was DTOs, now DTOs.Task
using TaskSalesManagement.API.Interfaces;
using TaskSalesManagement.API.Models;

namespace TaskSalesManagement.API.Services
{
    public class TaskService : ITaskService
    {
        private readonly AppDbContext _context;

        public TaskService(AppDbContext context)
        {
            _context = context;
        }

        // ─────────────────────────────────────────────
        // GET ALL TASKS WITH PAGINATION
        // ─────────────────────────────────────────────
        public async Task<PagedResult<TaskResponseDto>> GetAllTasksAsync(
     PaginationParams pagination,
     string? userRole,
     int? employeeId)
        {
            var query = _context.Tasks
                .Include(t => t.Employee)
                .AsQueryable();

            // 🔥 MAIN FIX
            if (userRole != "Admin")
            {
                query = query.Where(t => t.AssignedEmployeeId == employeeId);
            }

            query = query.OrderByDescending(t => t.CreatedDate);

            var totalCount = await query.CountAsync();

            var tasks = await query
                .Skip((pagination.PageNumber - 1) * pagination.PageSize)
                .Take(pagination.PageSize)
                .ToListAsync();

            return PagedResult<TaskResponseDto>.Create(
                tasks.Select(MapToResponseDto),
                totalCount,
                pagination.PageNumber,
                pagination.PageSize
            );
        }

        // ─────────────────────────────────────────────
        // GET TASK BY ID
        // ─────────────────────────────────────────────
        public async Task<TaskResponseDto?> GetTaskByIdAsync(int id)
        {
            var task = await _context.Tasks
                .Include(t => t.Employee)
                .FirstOrDefaultAsync(t => t.TaskId == id);

            return task == null ? null : MapToResponseDto(task);
        }

        // ─────────────────────────────────────────────
        // GET TASKS BY EMPLOYEE
        // ─────────────────────────────────────────────
        public async Task<IEnumerable<TaskResponseDto>> GetTasksByEmployeeAsync(int employeeId)
        {
            var tasks = await _context.Tasks
                .Include(t => t.Employee)
                .Where(t => t.AssignedEmployeeId == employeeId)
                .OrderByDescending(t => t.CreatedDate)
                .ToListAsync();

            return tasks.Select(MapToResponseDto);
        }

        // ─────────────────────────────────────────────
        // GET TASKS BY STATUS
        // ─────────────────────────────────────────────
        public async Task<IEnumerable<TaskResponseDto>> GetTasksByStatusAsync(string status)
        {
            var tasks = await _context.Tasks
                .Include(t => t.Employee)
                .Where(t => t.Status.ToLower() == status.ToLower())
                .OrderByDescending(t => t.DueDate)
                .ToListAsync();

            return tasks.Select(MapToResponseDto);
        }

        // ─────────────────────────────────────────────
        // CREATE TASK
        // ─────────────────────────────────────────────
        public async Task<TaskResponseDto> CreateTaskAsync(CreateTaskDto createTaskDto)
        {
            var task = new TaskItem
            {
                Title = createTaskDto.Title,
                Description = createTaskDto.Description,
                AssignedEmployeeId = createTaskDto.AssignedEmployeeId,
                Priority = createTaskDto.Priority,
                Status = "Pending", // Always starts as Pending
                DueDate = createTaskDto.DueDate,
                EstimatedHours = createTaskDto.EstimatedHours,
                CreatedDate = DateTime.UtcNow
            };

            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();

            // Reload with Employee navigation property
            await _context.Entry(task)
                .Reference(t => t.Employee)
                .LoadAsync();

            return MapToResponseDto(task);
        }

        // ─────────────────────────────────────────────
        // UPDATE TASK
        // ─────────────────────────────────────────────
        public async Task<TaskResponseDto?> UpdateTaskAsync(int id, UpdateTaskDto updateTaskDto)
        {
            var task = await _context.Tasks
                .Include(t => t.Employee)
                .FirstOrDefaultAsync(t => t.TaskId == id);

            if (task == null) return null;

            task.Title = updateTaskDto.Title;
            task.Description = updateTaskDto.Description;
            task.AssignedEmployeeId = updateTaskDto.AssignedEmployeeId;
            task.Priority = updateTaskDto.Priority;
            task.Status = updateTaskDto.Status;
            task.DueDate = updateTaskDto.DueDate;
            task.EstimatedHours = updateTaskDto.EstimatedHours;
            task.Notes = updateTaskDto.Notes;
            task.LastModifiedDate = DateTime.UtcNow; // Audit trail

            await _context.SaveChangesAsync();

            // Reload employee after potential AssignedEmployeeId change
            await _context.Entry(task)
                .Reference(t => t.Employee)
                .LoadAsync();

            return MapToResponseDto(task);
        }

        // ─────────────────────────────────────────────
        // UPDATE TASK STATUS ONLY (PATCH operation)
        // ─────────────────────────────────────────────
        public async Task<TaskResponseDto?> UpdateTaskStatusAsync(int id, string status)
        {
            var task = await _context.Tasks
                .Include(t => t.Employee)
                .FirstOrDefaultAsync(t => t.TaskId == id);

            if (task == null) return null;

            task.Status = status;
            task.LastModifiedDate = DateTime.UtcNow;

            // If marking complete, record actual completion context
            if (status == "Completed")
                task.Notes = (task.Notes ?? "") + $" | Completed on: {DateTime.UtcNow:yyyy-MM-dd}";

            await _context.SaveChangesAsync();

            return MapToResponseDto(task);
        }

        // ─────────────────────────────────────────────
        // DELETE TASK
        // ─────────────────────────────────────────────
        public async Task<bool> DeleteTaskAsync(int id)
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task == null) return false;

            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();
            return true;
        }

        // ─────────────────────────────────────────────
        // PRIVATE HELPER: Model → DTO Mapping
        // ─────────────────────────────────────────────
        private static TaskResponseDto MapToResponseDto(TaskItem task)
        {
            return new TaskResponseDto
            {
                TaskId = task.TaskId,
                Title = task.Title,
                Description = task.Description,
                AssignedEmployeeId = task.AssignedEmployeeId,

                // Show employee name if loaded, otherwise null
                AssignedEmployeeName = task.Employee?.Name,

                Priority = task.Priority,
                Status = task.Status,
                DueDate = task.DueDate,
                CreatedDate = task.CreatedDate,
                LastModifiedDate = task.LastModifiedDate,
                EstimatedHours = task.EstimatedHours,
                ActualHours = task.ActualHours,
                Notes = task.Notes,

                // Computed: Is this task overdue?
                IsOverdue = task.DueDate.HasValue
                            && task.DueDate.Value < DateTime.UtcNow
                            && task.Status != "Completed"
            };
        }
    }
}