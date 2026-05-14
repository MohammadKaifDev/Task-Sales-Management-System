// Models/TaskItem.cs
// Updated in Phase 2 to add the Employee relationship.
// AssignedEmployeeId is the Foreign Key that links Task → Employee.

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TaskSalesManagement.API.Models
{
    public class TaskItem
    {
        // ─────────────────────────────────────────────
        // PRIMARY KEY
        // ─────────────────────────────────────────────
        [Key]
        public int TaskId { get; set; }

        // ─────────────────────────────────────────────
        // TASK DETAILS
        // ─────────────────────────────────────────────

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string? Description { get; set; }

        // ─────────────────────────────────────────────
        // FOREIGN KEY - Links to Employee table
        // Nullable because a task might not be assigned yet
        // ─────────────────────────────────────────────
        [ForeignKey("Employee")]
        public int? AssignedEmployeeId { get; set; }

        // Navigation Property - EF Core loads the related Employee
        public virtual Employee? Employee { get; set; }

        // ─────────────────────────────────────────────
        // STATUS & PRIORITY
        // ─────────────────────────────────────────────

        [Required]
        [MaxLength(20)]
        public string Priority { get; set; } = "Medium"; // Low | Medium | High

        [Required]
        [MaxLength(50)]
        public string Status { get; set; } = "Pending";  // Pending | In Progress | Completed

        // ─────────────────────────────────────────────
        // DATES
        // ─────────────────────────────────────────────
        public DateTime? DueDate { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        public DateTime? LastModifiedDate { get; set; }

        // ─────────────────────────────────────────────
        // ADDITIONAL FIELDS
        // ─────────────────────────────────────────────
        [Column(TypeName = "decimal(18,2)")]
        public decimal? EstimatedHours { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? ActualHours { get; set; }

        // Notes or comments about this task
        [MaxLength(2000)]
        public string? Notes { get; set; }
    }
}