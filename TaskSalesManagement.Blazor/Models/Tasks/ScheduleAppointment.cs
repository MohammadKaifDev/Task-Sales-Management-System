// Models/Tasks/ScheduleAppointment.cs
// The single DTO used for all SfSchedule operations.
// Field names must match ScheduleField configuration exactly.
// Extra fields (Priority, Status, EmployeeId) carry task-specific
// data through the editor so we can call the backend correctly.

namespace TaskSalesManagement.Blazor.Models.Tasks
{
    public class ScheduleAppointment
    {
        // ── REQUIRED BY SfSchedule ────────────────────────
        // These are mapped in <ScheduleField> configuration

        /// <summary>Maps to TaskId. 0 = new unsaved appointment.</summary>
        public int Id { get; set; }

        /// <summary>Maps to Task Title shown on calendar block.</summary>
        public string Subject { get; set; } = string.Empty;

        /// <summary>Start of appointment (DueDate 09:00).</summary>
        public DateTime StartTime { get; set; }

        /// <summary>End of appointment (DueDate 10:00).</summary>
        public DateTime EndTime { get; set; }

        /// <summary>Full-day event flag.</summary>
        public bool IsAllDay { get; set; } = false;

        /// <summary>Description shown in editor popup.</summary>
        public string Description { get; set; } = string.Empty;

        // ── TASK-SPECIFIC FIELDS ──────────────────────────
        // Included so the editor popup can surface them.

        /// <summary>Background color driven by task status.</summary>
        public string CategoryColor { get; set; } = "#f59e0b";

        /// <summary>Task priority: Low | Medium | High | Critical.</summary>
        public string Priority { get; set; } = "Medium";

        /// <summary>Task status: Pending | InProgress | Completed | Cancelled.</summary>
        public string Status { get; set; } = "Pending";

        /// <summary>Linked employee ID for assignment.</summary>
        public int? EmployeeId { get; set; }

        /// <summary>Assigned employee display name.</summary>
        public string AssigneeName { get; set; } = string.Empty;

        /// <summary>The original due date from backend.</summary>
        public DateTime DueDate { get; set; }
    }
}