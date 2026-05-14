// DTOs/Sale/CreateSaleDto.cs
// Used for POST /api/sales - creating a new sale record.
// TotalAmount is NOT included here - it is calculated server-side
// to prevent clients from sending incorrect totals.

using System.ComponentModel.DataAnnotations;

namespace TaskSalesManagement.API.DTOs.Sale
{
    public class CreateSaleDto
    {
        // ─────────────────────────────────────────────
        // PRODUCT FIELDS
        // ─────────────────────────────────────────────
        public string Status { get; set; } = "Pending";

        [Required(ErrorMessage = "Product name is required")]
        [MaxLength(200, ErrorMessage = "Product name cannot exceed 200 characters")]
        public string ProductName { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? Category { get; set; }

        [MaxLength(50)]
        public string? ProductCode { get; set; }

        // ─────────────────────────────────────────────
        // SALE FIGURES
        // ─────────────────────────────────────────────

        [Required(ErrorMessage = "Quantity is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1")]
        public int Quantity { get; set; }

        [Required(ErrorMessage = "Unit price is required")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Unit price must be greater than 0")]
        public decimal UnitPrice { get; set; }

        [Range(0, 100, ErrorMessage = "Discount must be between 0 and 100")]
        public decimal DiscountPercent { get; set; } = 0;

        // ─────────────────────────────────────────────
        // SALE METADATA
        // ─────────────────────────────────────────────

        [MaxLength(50)]
        public string? SaleChannel { get; set; }

        [MaxLength(200)]
        public string? CustomerName { get; set; }

        [MaxLength(200)]
        [EmailAddress(ErrorMessage = "Invalid customer email format")]
        public string? CustomerEmail { get; set; }

        [MaxLength(100)]
        public string? Region { get; set; }

        [MaxLength(1000)]
        public string? Notes { get; set; }

        // ─────────────────────────────────────────────
        // DATE & EMPLOYEE
        // ─────────────────────────────────────────────

        [Required(ErrorMessage = "Sale date is required")]
        public DateTime SaleDate { get; set; } = DateTime.UtcNow;

        [Required(ErrorMessage = "Employee ID is required")]
        [Range(1, int.MaxValue, ErrorMessage = "A valid Employee ID is required")]
        public int EmployeeId { get; set; }
    }
}