// DTOs/Task/UpdateTaskDto.cs
// UPDATED: Added Notes and ActualHours fields to match TaskItem model

using System.ComponentModel.DataAnnotations;

namespace TaskSalesManagement.API.DTOs.Task
{
    public class UpdateTaskDto
    {
        [Required(ErrorMessage = "Title is required")]
        [MaxLength(200, ErrorMessage = "Title cannot exceed 200 characters")]
        public string Title { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string? Description { get; set; }

        public int? AssignedEmployeeId { get; set; }

        [Required(ErrorMessage = "Priority is required")]
        [RegularExpression("^(Low|Medium|High)$",
            ErrorMessage = "Priority must be: Low, Medium, or High")]
        public string Priority { get; set; } = "Medium";

        [Required(ErrorMessage = "Status is required")]
        [RegularExpression("^(Pending|In Progress|Completed|Cancelled)$",
            ErrorMessage = "Status must be: Pending, In Progress, or Completed")]
        public string Status { get; set; } = "Pending";

        public DateTime? DueDate { get; set; }

        [Range(0, 9999, ErrorMessage = "Estimated hours must be a positive number")]
        public decimal? EstimatedHours { get; set; }

        [Range(0, 9999, ErrorMessage = "Actual hours must be a positive number")]
        public decimal? ActualHours { get; set; }

        // ✅ NEW: Allows updating task notes
        [MaxLength(2000)]
        public string? Notes { get; set; }
    }
}