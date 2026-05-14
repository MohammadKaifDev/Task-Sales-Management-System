// Services/Interfaces/IDashboardService.cs
// Contract for all dashboard and analytics data operations.
// Calls the existing backend analytics endpoints:
//   GET /api/sales/analytics/dashboard-summary
//   GET /api/sales/analytics/monthly-summary
//   GET /api/sales/analytics/employee-performance
//   GET /api/sales/analytics/top-products

using TaskSalesManagement.Blazor.Models.Common;
using TaskSalesManagement.Blazor.Models.Sales;
using TaskSalesManagement.Blazor.Models.Tasks;
using TaskSalesManagement.Blazor.Models.Dashboard;

namespace TaskSalesManagement.Blazor.Services.Interfaces
{
    public interface IDashboardService
    {
        // GET /api/sales/analytics/dashboard-summary
        Task<ApiResponse<DashboardSummary>> GetDashboardSummaryAsync();

        // GET /api/sales/analytics/monthly-summary?year=2024
        Task<ApiResponse<List<MonthlySalesSummary>>> GetMonthlySalesAsync(int? year = null);

        // GET /api/sales/analytics/employee-performance
        Task<ApiResponse<List<EmployeePerformance>>> GetEmployeePerformanceAsync();

        // GET /api/sales/analytics/top-products?topCount=5
        Task<ApiResponse<List<TopProduct>>> GetTopProductsAsync(int topCount = 5);

        // GET /api/tasks  (for task stats on dashboard)
        Task<ApiResponse<PagedResult<TaskResponse>>> GetTasksForDashboardAsync();
    }
}