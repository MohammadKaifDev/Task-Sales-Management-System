// DTOs/Task/UpdateTaskStatusDto.cs
// Small DTO used exclusively for PATCH /api/tasks/{id}/status
// Only updates the Status field, nothing else.

using System.ComponentModel.DataAnnotations;

namespace TaskSalesManagement.API.DTOs.Task
{
    public class UpdateTaskStatusDto
    {
        [Required(ErrorMessage = "Status is required")]
        [RegularExpression("^(Pending|In Progress|Completed)$",
            ErrorMessage = "Status must be: Pending, In Progress, or Completed")]
        public string Status { get; set; } = string.Empty;
    }
}