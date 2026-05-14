// Models/Sales/SaleModels.cs
// DTOs for Sales module - match backend Sale DTOs exactly.

using System.ComponentModel.DataAnnotations;

namespace TaskSalesManagement.Blazor.Models.Sales
{
    // ── SALE RESPONSE (from API) ──────────────────────────────
    public class SaleResponse
    {
        public int SaleId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal DiscountPercent { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = string.Empty;
        public int EmployeeId { get; set; }
        public string? EmployeeName { get; set; }
        public DateTime SaleDate { get; set; }
        public string? Notes { get; set; }
    }

    // ── CREATE SALE ───────────────────────────────────────────
    public class CreateSaleRequest
    {
        [Required(ErrorMessage = "Product name is required")]
        [MaxLength(200)]
        public string ProductName { get; set; } = string.Empty;

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1")]
        public int Quantity { get; set; } = 1;

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Unit price must be greater than 0")]
        public decimal UnitPrice { get; set; }

        [Range(0, 100, ErrorMessage = "Discount must be between 0 and 100")]
        public decimal DiscountPercent { get; set; } = 0;

        [Required(ErrorMessage = "Employee is required")]
        public int EmployeeId { get; set; }

        [Required]
        public DateTime SaleDate { get; set; } = DateTime.Today;

        public string? Notes { get; set; }
    }

    // ── UPDATE SALE ───────────────────────────────────────────
    public class UpdateSaleRequest
    {
        [Required(ErrorMessage = "Product name is required")]
        [MaxLength(200)]
        public string ProductName { get; set; } = string.Empty;

        [Required]
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }

        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal UnitPrice { get; set; }

        [Range(0, 100)]
        public decimal DiscountPercent { get; set; }

        [Required]
        public int EmployeeId { get; set; }

        [Required]
        public DateTime SaleDate { get; set; }

        public string? Notes { get; set; }
    }

    // ── SALE STATUS OPTIONS ───────────────────────────────────
    public static class SaleStatus
    {
        public const string Pending = "Pending";
        public const string Completed = "Completed";
        public const string Cancelled = "Cancelled";
        public const string Refunded = "Refunded";

        public static List<string> All =>
            new() { Pending, Completed, Cancelled, Refunded };
    }

    // ── DASHBOARD ANALYTICS MODELS ────────────────────────────
    //public class DashboardSummary
    //{
    //    public decimal TotalRevenue { get; set; }
    //    public int TotalSales { get; set; }
    //    public decimal AverageOrderValue { get; set; }
    //    public int TotalTasks { get; set; }
    //    public int TotalEmployees { get; set; }
    //    public int PendingTasks { get; set; }
    //    public int CompletedTasks { get; set; }
    //}

    public class MonthlySalesSummary
    {
        public int Month { get; set; }
        public string MonthName { get; set; } = string.Empty;
        public int Year { get; set; }
        public decimal TotalRevenue { get; set; }
        public int TotalSales { get; set; }
    }

    public class EmployeePerformance
    {
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public int TotalSales { get; set; }
        public decimal TotalRevenue { get; set; }
    }

    public class TopProduct
    {
        public string ProductName { get; set; } = string.Empty;
        public int TotalQuantity { get; set; }
        public decimal TotalRevenue { get; set; }
    }
}