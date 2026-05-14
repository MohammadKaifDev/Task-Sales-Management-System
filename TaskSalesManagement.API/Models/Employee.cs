using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TaskSalesManagement.API.Models
{
    public class Employee
    {
        // ─────────────────────────────────────────────
        // PRIMARY KEY
        // ─────────────────────────────────────────────

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int EmployeeId { get; set; }

        // ─────────────────────────────────────────────
        // PERSONAL INFORMATION
        // ─────────────────────────────────────────────

        // Employee's full name - required
        [Required(ErrorMessage = "Employee name is required")]
        [MaxLength(150, ErrorMessage = "Name cannot exceed 150 characters")]
        public string Name { get; set; } = string.Empty;

        // Work email address - must be unique across employees
        [Required(ErrorMessage = "Email is required")]
        [MaxLength(200)]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; } = string.Empty;

        // Contact phone number - optional
        [MaxLength(20)]
        public string? Phone { get; set; }

        // ─────────────────────────────────────────────
        // ORGANIZATIONAL INFORMATION
        // ─────────────────────────────────────────────

        // Department: HR, Sales, IT, Finance, Operations
        [Required(ErrorMessage = "Department is required")]
        [MaxLength(100)]
        public string Department { get; set; } = string.Empty;

        // Job title: Junior Developer, Sales Executive, Manager etc.
        [MaxLength(150)]
        public string? JobTitle { get; set; }

        // Role for access control: Admin or User (used in Phase 5 JWT)
        [Required]
        [MaxLength(20)]
        public string Role { get; set; } = "User";  // Admin | User

        // ─────────────────────────────────────────────
        // EMPLOYMENT DATES
        // ─────────────────────────────────────────────

        // Date the employee joined the company
        [Required]
        public DateTime JoiningDate { get; set; } = DateTime.UtcNow;

        // If set, the employee has left the company (soft delete alternative)
        public DateTime? TerminationDate { get; set; }

        // ─────────────────────────────────────────────
        // SALARY INFORMATION
        // ─────────────────────────────────────────────

        // Monthly salary stored with 2 decimal precision
        [Column(TypeName = "decimal(18,2)")]
        public decimal? Salary { get; set; }

        // ─────────────────────────────────────────────
        // STATUS
        // ─────────────────────────────────────────────

        // Is this employee currently active?
        public bool IsActive { get; set; } = true;

        // Timestamp when this record was created
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        // Timestamp for last update (useful for audit trails)
        public DateTime? LastModifiedDate { get; set; }

        // ─────────────────────────────────────────────
        // NAVIGATION PROPERTIES (Relationships)
        // EF Core uses these to create Foreign Keys
        // ─────────────────────────────────────────────

        // One Employee → Many Tasks (assigned tasks)
        public virtual ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
        public ICollection<Sale> Sales { get; set; } = new List<Sale>();
        // One Employee → Many Sales (sales they recorded)
        // This will be linked when we add Sale model in Phase 3
        // public virtual ICollection<Sale> Sales { get; set; } = new List<Sale>();
    }
}