// DTOs/Task/TaskResponseDto.cs
// UPDATED: Added AssignedEmployeeName, IsOverdue, LastModifiedDate, ActualHours, Notes
// These fields are now populated by TaskService.MapToResponseDto()

namespace TaskSalesManagement.API.DTOs.Task
{
    public class TaskResponseDto
    {
        public int TaskId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }

        // Foreign key value
        public int? AssignedEmployeeId { get; set; }

        // ✅ NEW: Human-readable employee name (from navigation property)
        public string? AssignedEmployeeName { get; set; }

        public string Priority { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime? DueDate { get; set; }
        public DateTime CreatedDate { get; set; }

        // ✅ NEW: Tracks when the task was last modified
        public DateTime? LastModifiedDate { get; set; }

        public decimal? EstimatedHours { get; set; }

        // ✅ NEW: Actual hours logged after completion
        public decimal? ActualHours { get; set; }

        // ✅ NEW: Task notes and comments
        public string? Notes { get; set; }

        // ✅ NEW: Computed flag - true if past due and not completed
        public bool IsOverdue { get; set; }
    }
}