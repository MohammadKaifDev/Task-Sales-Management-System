// Models/Sale.cs
// The Sale entity maps to the 'Sales' table in SQL Server.
// Each sale record belongs to one Employee (the person who made the sale).
// This model is analytics-ready with all fields needed for dashboard reporting.

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TaskSalesManagement.API.Models
{
    public class Sale
    {
        // ─────────────────────────────────────────────
        // PRIMARY KEY
        // ─────────────────────────────────────────────

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int SaleId { get; set; }

        // ─────────────────────────────────────────────
        // PRODUCT INFORMATION
        // ─────────────────────────────────────────────

        // Name of the product sold
        [Required(ErrorMessage = "Product name is required")]
        [MaxLength(200, ErrorMessage = "Product name cannot exceed 200 characters")]
        public string ProductName { get; set; } = string.Empty;

        // Product category for grouping in analytics (e.g. Electronics, Software)
        [MaxLength(100)]
        public string? Category { get; set; }

        // Optional product SKU or code for reference
        [MaxLength(50)]
        public string? ProductCode { get; set; }

        // ─────────────────────────────────────────────
        // SALE FIGURES
        // ─────────────────────────────────────────────

        // How many units were sold
        [Required(ErrorMessage = "Quantity is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1")]
        public int Quantity { get; set; }

        // Price per unit at the time of sale
        [Required(ErrorMessage = "Unit price is required")]
        [Column(TypeName = "decimal(18,2)")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Unit price must be greater than 0")]
        public decimal UnitPrice { get; set; }

        // Discount percentage applied (0.00 to 100.00)
        [Column(TypeName = "decimal(5,2)")]
        [Range(0, 100, ErrorMessage = "Discount must be between 0 and 100")]
        public decimal DiscountPercent { get; set; } = 0;

        // TotalAmount = (Quantity × UnitPrice) - Discount
        // Computed and stored for fast analytics queries
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        // ─────────────────────────────────────────────
        // SALE METADATA
        // ─────────────────────────────────────────────

        // Current status of the sale
        // Values: Pending | Confirmed | Shipped | Delivered | Cancelled | Refunded
        [Required]
        [MaxLength(50)]
        public string Status { get; set; } = "Pending";

        // Sales channel: Online | In-Store | Phone | Partner
        [MaxLength(50)]
        public string? SaleChannel { get; set; }

        // Customer name or company (optional for B2B tracking)
        [MaxLength(200)]
        public string? CustomerName { get; set; }

        // Customer contact email
        [MaxLength(200)]
        [EmailAddress]
        public string? CustomerEmail { get; set; }

        // Region or territory for geographic analytics
        [MaxLength(100)]
        public string? Region { get; set; }

        // Free-text notes about this sale
        [MaxLength(1000)]
        public string? Notes { get; set; }

        // ─────────────────────────────────────────────
        // DATES
        // ─────────────────────────────────────────────

        // When this sale was made
        [Required]
        public DateTime SaleDate { get; set; } = DateTime.UtcNow;

        // When the record was created in the system
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        // Last update timestamp for audit trail
        public DateTime? LastModifiedDate { get; set; }

        // ─────────────────────────────────────────────
        // FOREIGN KEY → Employee
        // ─────────────────────────────────────────────

        // The employee who recorded or made this sale
        [Required(ErrorMessage = "Employee ID is required")]
        public int EmployeeId { get; set; }

        // Navigation property - EF Core loads Employee details
        [ForeignKey(nameof(EmployeeId))]
        public virtual Employee? Employee { get; set; }
    }
}