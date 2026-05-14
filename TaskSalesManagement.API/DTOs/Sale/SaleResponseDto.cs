// DTOs/Sale/SaleResponseDto.cs
// Returned on all GET responses for Sales.
// Includes computed fields and employee name for display purposes.
// Also contains SalesSummaryDto for lightweight list/dropdown usage
// and SalesAnalyticsDto for dashboard reporting.

namespace TaskSalesManagement.API.DTOs.Sale
{
    /// <summary>
    /// Full sale record returned on GET /api/sales and GET /api/sales/{id}
    /// </summary>
    public class SaleResponseDto
    {
        // ─────────────────────────────────────────────
        // IDENTIFIERS
        // ─────────────────────────────────────────────
        public int SaleId { get; set; }

        // ─────────────────────────────────────────────
        // PRODUCT INFORMATION
        // ─────────────────────────────────────────────
        public string ProductName { get; set; } = string.Empty;
        public string? Category { get; set; }
        public string? ProductCode { get; set; }

        // ─────────────────────────────────────────────
        // SALE FIGURES
        // ─────────────────────────────────────────────
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal DiscountPercent { get; set; }
        public decimal TotalAmount { get; set; }

        // Computed: raw discount value in currency
        public decimal DiscountAmount => Math.Round(
            (Quantity * UnitPrice) * (DiscountPercent / 100), 2);

        // ─────────────────────────────────────────────
        // STATUS & METADATA
        // ─────────────────────────────────────────────
        public string Status { get; set; } = string.Empty;
        public string? SaleChannel { get; set; }
        public string? CustomerName { get; set; }
        public string? CustomerEmail { get; set; }
        public string? Region { get; set; }
        public string? Notes { get; set; }

        // ─────────────────────────────────────────────
        // DATES
        // ─────────────────────────────────────────────
        public DateTime SaleDate { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? LastModifiedDate { get; set; }

        // ─────────────────────────────────────────────
        // EMPLOYEE DETAILS (from navigation property)
        // ─────────────────────────────────────────────
        public int EmployeeId { get; set; }
        public string? EmployeeName { get; set; }
        public string? EmployeeDepartment { get; set; }
    }

    // ─────────────────────────────────────────────────────────
    // ANALYTICS DTOs - Used by dashboard and reporting endpoints
    // ─────────────────────────────────────────────────────────

    /// <summary>
    /// Monthly sales summary for trend charts on the analytics dashboard
    /// </summary>
    public class MonthlySalesSummaryDto
    {
        public int Year { get; set; }
        public int Month { get; set; }

        // Display label e.g. "Jan 2024"
        public string MonthLabel =>
            new DateTime(Year, Month, 1).ToString("MMM yyyy");

        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal AverageOrderValue { get; set; }
    }

    /// <summary>
    /// Per-employee sales performance summary for leaderboard/reporting
    /// </summary>
    public class EmployeeSalesPerformanceDto
    {
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public string? Department { get; set; }
        public int TotalSales { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal AverageSaleValue { get; set; }
    }

    /// <summary>
    /// Top-selling products summary for product analytics
    /// </summary>
    public class TopProductDto
    {
        public string ProductName { get; set; } = string.Empty;
        public string? Category { get; set; }
        public int TotalUnitsSold { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal AverageOrderValue { get; set; }
    }

    /// <summary>
    /// High-level KPI snapshot for the dashboard header cards
    /// </summary>
    public class SalesDashboardSummaryDto
    {
        public decimal TotalRevenue { get; set; }
        public int TotalOrders { get; set; }
        public decimal AverageOrderValue { get; set; }
        public int TotalUnitsSold { get; set; }

        // Count of sales grouped by status
        public Dictionary<string, int> SalesByStatus { get; set; }
            = new Dictionary<string, int>();

        // ── EMPLOYEE FIELDS (new) ─────────────────────
        /// <summary>Total employees in the Employees table.</summary>
        public int TotalEmployees { get; set; }

        /// <summary>Employees where IsActive = true.</summary>
        public int ActiveEmployees { get; set; }

        // ── TASK FIELDS (new) ─────────────────────────
        /// <summary>Total tasks in the Tasks table.</summary>
        public int TotalTasks { get; set; }

        /// <summary>Tasks where Status = "Pending".</summary>
        public int PendingTasks { get; set; } 

        /// <summary>Tasks where Status = "InProgress".</summary>
        public int InProgressTasks { get; set; }

        /// <summary>Tasks where Status = "Completed".</summary>
        public int CompletedTasks { get; set; }

        /// <summary>Tasks where Status = "Cancelled".</summary>
        public int CancelledTasks { get; set; }
    }
}