// Models/Dashboard/DashboardModels.cs
// Models used for dashboard cards and chart data binding.

namespace TaskSalesManagement.Blazor.Models.Dashboard
{
    // ── DASHBOARD SUMMARY ─────────────────────────────────────
    // Maps to SalesDashboardSummaryDto from the API.
    // Returned by GET /api/sales/analytics/dashboard-summary
    public class DashboardSummary
    {
        // ── Sales ──────────────────────────────────────
        public decimal TotalRevenue { get; set; }
        public int TotalOrders { get; set; }
        public decimal AverageOrderValue { get; set; }
        public int TotalUnitsSold { get; set; }

        public Dictionary<string, int> SalesByStatus { get; set; }
            = new Dictionary<string, int>();

        // ── Employees ──────────────────────────────────
        public int TotalEmployees { get; set; }
        public int ActiveEmployees { get; set; }

        // ── Tasks ───────────────────────────────────────
        public int TotalTasks { get; set; }
        public int PendingTasks { get; set; }
        public int InProgressTasks { get; set; }
        public int CompletedTasks { get; set; }
        public int CancelledTasks { get; set; }
    }

    // ── SUMMARY CARDS ─────────────────────────────────────────
    public class SummaryCard
    {
        public string Title { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;
        public string? Trend { get; set; }
        public string? TrendColor { get; set; }
    }

    // ── CHART DATA POINT ──────────────────────────────────────
    public class ChartDataPoint
    {
        public string Label { get; set; } = string.Empty;
        public decimal Value { get; set; }
        public string? Color { get; set; }
    }

    // ── TASK STATUS CHART DATA ────────────────────────────────
    public class TaskStatusData
    {
        public string Status { get; set; } = string.Empty;
        public int Count { get; set; }
    }
}