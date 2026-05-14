// Services/DashboardService.cs
// Fetches all dashboard analytics data from the backend API.
// Uses HttpService which auto-attaches the JWT Bearer token.

using TaskSalesManagement.Blazor.Helpers;
using TaskSalesManagement.Blazor.Models.Common;
using TaskSalesManagement.Blazor.Models.Sales;
using TaskSalesManagement.Blazor.Models.Tasks;
using TaskSalesManagement.Blazor.Services.Interfaces;
using TaskSalesManagement.Blazor.Models.Dashboard;

namespace TaskSalesManagement.Blazor.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly HttpService _http;
        private readonly ILogger<DashboardService> _logger;

        public DashboardService(
            HttpService http,
            ILogger<DashboardService> logger)
        {
            _http = http;
            _logger = logger;
        }

        // ─────────────────────────────────────────────
        // GET DASHBOARD SUMMARY
        // GET /api/sales/analytics/dashboard-summary
        // Returns: TotalRevenue, TotalSales, TotalTasks,
        //          TotalEmployees, PendingTasks, CompletedTasks
        // ─────────────────────────────────────────────
        public async Task<ApiResponse<DashboardSummary>> GetDashboardSummaryAsync()
        {
            try
            {
                return await _http.GetAsync<DashboardSummary>(
                    "sales/analytics/dashboard-summary");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get dashboard summary");
                return new ApiResponse<DashboardSummary>
                {
                    Success = false,
                    Message = "Failed to load dashboard summary."
                };
            }
        }

        // ─────────────────────────────────────────────
        // GET MONTHLY SALES
        // GET /api/sales/analytics/monthly-summary?year=2024
        // Returns: list of monthly revenue + sales count
        // ─────────────────────────────────────────────
        public async Task<ApiResponse<List<MonthlySalesSummary>>>
            GetMonthlySalesAsync(int? year = null)
        {
            try
            {
                var currentYear = year ?? DateTime.Now.Year;
                return await _http.GetAsync<List<MonthlySalesSummary>>(
                    $"sales/analytics/monthly-summary?year={currentYear}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get monthly sales");
                return new ApiResponse<List<MonthlySalesSummary>>
                {
                    Success = false,
                    Message = "Failed to load monthly sales data."
                };
            }
        }

        // ─────────────────────────────────────────────
        // GET EMPLOYEE PERFORMANCE
        // GET /api/sales/analytics/employee-performance
        // Returns: list of employees with sales count + revenue
        // ─────────────────────────────────────────────
        public async Task<ApiResponse<List<EmployeePerformance>>>
            GetEmployeePerformanceAsync()
        {
            try
            {
                return await _http.GetAsync<List<EmployeePerformance>>(
                    "sales/analytics/employee-performance");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get employee performance");
                return new ApiResponse<List<EmployeePerformance>>
                {
                    Success = false,
                    Message = "Failed to load employee performance data."
                };
            }
        }

        // ─────────────────────────────────────────────
        // GET TOP PRODUCTS
        // GET /api/sales/analytics/top-products?topCount=5
        // Returns: top selling products by revenue
        // ─────────────────────────────────────────────
        public async Task<ApiResponse<List<TopProduct>>>
            GetTopProductsAsync(int topCount = 5)
        {
            try
            {
                return await _http.GetAsync<List<TopProduct>>(
                    $"sales/analytics/top-products?topCount={topCount}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get top products");
                return new ApiResponse<List<TopProduct>>
                {
                    Success = false,
                    Message = "Failed to load top products."
                };
            }
        }

        // ─────────────────────────────────────────────
        // GET TASKS FOR DASHBOARD
        // GET /api/tasks?pageSize=100
        // Used for task status breakdown on dashboard
        // ─────────────────────────────────────────────
        public async Task<ApiResponse<PagedResult<TaskResponse>>>
            GetTasksForDashboardAsync()
        {
            try
            {
                return await _http.GetAsync<PagedResult<TaskResponse>>(
                    "tasks?pageNumber=1&pageSize=100");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get tasks for dashboard");
                return new ApiResponse<PagedResult<TaskResponse>>
                {
                    Success = false,
                    Message = "Failed to load task data."
                };
            }
        }
    }
}