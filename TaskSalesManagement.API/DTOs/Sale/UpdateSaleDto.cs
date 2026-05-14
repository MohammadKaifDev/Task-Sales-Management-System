// DTOs/Sale/UpdateSaleDto.cs
// Used for PUT /api/sales/{id} - updating an existing sale record.
// Includes Status field (not in CreateSaleDto) since status is
// managed after creation (e.g. Confirmed → Shipped → Delivered).

using System.ComponentModel.DataAnnotations;

namespace TaskSalesManagement.API.DTOs.Sale
{
    public class UpdateSaleDto
    {
        // ─────────────────────────────────────────────
        // PRODUCT FIELDS
        // ─────────────────────────────────────────────

        [Required(ErrorMessage = "Product name is required")]
        [MaxLength(200)]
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
        // STATUS - Only editable after creation
        // ─────────────────────────────────────────────

        [Required(ErrorMessage = "Status is required")]
        [RegularExpression(
            "^(Pending|Confirmed|Shipped|Delivered|Cancelled|Refunded)$",
            ErrorMessage = "Status must be: Pending, Confirmed, Shipped, Delivered, Cancelled, or Refunded")]
        public string Status { get; set; } = "Pending";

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
        public DateTime SaleDate { get; set; }

        [Required(ErrorMessage = "Employee ID is required")]
        [Range(1, int.MaxValue, ErrorMessage = "A valid Employee ID is required")]
        public int EmployeeId { get; set; }
    }
}