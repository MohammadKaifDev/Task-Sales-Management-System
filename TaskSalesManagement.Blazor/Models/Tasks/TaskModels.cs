// Models/Tasks/TaskModels.cs
// DTOs for Task module - match backend Task DTOs exactly.

using System.ComponentModel.DataAnnotations;

namespace TaskSalesManagement.Blazor.Models.Tasks
{
    // ── TASK RESPONSE (from API) ──────────────────────────────
    public class TaskResponse
    {
        public int TaskId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int? AssignedEmployeeId { get; set; }
        public string? AssignedEmployeeName { get; set; }
        public string Priority { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime DueDate { get; set; }
        public DateTime CreatedDate { get; set; }
    }

    // ── CREATE TASK ───────────────────────────────────────────
    public class CreateTaskRequest
    {
        [Required(ErrorMessage = "Title is required")]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        public int? AssignedEmployeeId { get; set; }

        [Required(ErrorMessage = "Priority is required")]
        public string Priority { get; set; } = "Medium";

        [Required(ErrorMessage = "Status is required")]
        public string Status { get; set; } = "Pending";

        [Required(ErrorMessage = "Due date is required")]
        public DateTime DueDate { get; set; } = DateTime.Today.AddDays(7);
    }

    // ── UPDATE TASK ───────────────────────────────────────────
    public class UpdateTaskRequest
    {
        [Required(ErrorMessage = "Title is required")]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        public int? AssignedEmployeeId { get; set; }

        [Required]
        public string Priority { get; set; } = "Medium";

        [Required]
        public string Status { get; set; } = "Pending";

        [Required]
        public DateTime DueDate { get; set; }
    }

    // ── UPDATE STATUS ONLY ────────────────────────────────────
    public class UpdateTaskStatusRequest
    {
        [Required]
        public string Status { get; set; } = string.Empty;
    }

    // ── TASK PRIORITY OPTIONS ─────────────────────────────────
    public static class TaskPriority
    {
        public const string Low = "Low";
        public const string Medium = "Medium";
        public const string High = "High";
        public const string Critical = "Critical";

        public static List<string> All => new() { Low, Medium, High, Critical };
    }

    // ── TASK STATUS OPTIONS ───────────────────────────────────
    public static class TaskStatus
{
    public const string Pending = "Pending";
    public const string InProgress = "In Progress";
    public const string Completed = "Completed";
    public const string Cancelled = "Cancelled";

    public static readonly List<string> All =
    [
        Pending,
        InProgress,
        Completed,
        Cancelled
    ];
}
}