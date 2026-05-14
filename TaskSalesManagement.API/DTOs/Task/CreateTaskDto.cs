// DTOs/Task/CreateTaskDto.cs
// UPDATED: Namespace corrected to DTOs.Task subfolder

using System.ComponentModel.DataAnnotations;

namespace TaskSalesManagement.API.DTOs.Task
{
    public class CreateTaskDto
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

        public DateTime? DueDate { get; set; }

        [Range(0, 9999, ErrorMessage = "Estimated hours must be a positive number")]
        public decimal? EstimatedHours { get; set; }
    }
}