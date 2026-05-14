// Interfaces/ISaleService.cs
// Defines the contract for all Sales operations.
// The SalesController depends only on this interface,
// not the concrete SaleService - following Dependency Inversion principle.

using TaskSalesManagement.API.Common;
using TaskSalesManagement.API.DTOs.Sale;

namespace TaskSalesManagement.API.Interfaces
{
    public interface ISaleService
    {
        // ─────────────────────────────────────────────
        // READ OPERATIONS
        // ─────────────────────────────────────────────

        /// <summary>Get all sales with pagination</summary>
        Task<PagedResult<SaleResponseDto>> GetAllSalesAsync(PaginationParams pagination);

        /// <summary>Get a single sale by its ID</summary>
        Task<SaleResponseDto?> GetSaleByIdAsync(int id);

        /// <summary>Get all sales made by a specific employee</summary>
        Task<IEnumerable<SaleResponseDto>> GetSalesByEmployeeAsync(int employeeId);

        /// <summary>Get all sales filtered by status</summary>
        Task<IEnumerable<SaleResponseDto>> GetSalesByStatusAsync(string status);

        /// <summary>Get all sales within a date range (for reporting)</summary>
        Task<IEnumerable<SaleResponseDto>> GetSalesByDateRangeAsync(
            DateTime startDate, DateTime endDate);

        // ─────────────────────────────────────────────
        // WRITE OPERATIONS
        // ─────────────────────────────────────────────

        /// <summary>Create a new sale record</summary>
        Task<SaleResponseDto> CreateSaleAsync(CreateSaleDto createDto);

        /// <summary>Update an existing sale record</summary>
        Task<SaleResponseDto?> UpdateSaleAsync(int id, UpdateSaleDto updateDto);

        /// <summary>Update only the status of a sale (PATCH)</summary>
        Task<SaleResponseDto?> UpdateSaleStatusAsync(int id, string status);

        /// <summary>Permanently delete a sale record</summary>
        Task<bool> DeleteSaleAsync(int id);

        // ─────────────────────────────────────────────
        // ANALYTICS OPERATIONS
        // ─────────────────────────────────────────────

        /// <summary>Monthly revenue and order count grouped by year/month</summary>
        Task<IEnumerable<MonthlySalesSummaryDto>> GetMonthlySalesSummaryAsync(int year);

        /// <summary>Revenue and order count broken down per employee</summary>
        Task<IEnumerable<EmployeeSalesPerformanceDto>> GetEmployeeSalesPerformanceAsync();

        /// <summary>Top N products by total revenue</summary>
        Task<IEnumerable<TopProductDto>> GetTopProductsAsync(int topCount = 5);

        /// <summary>High-level KPI snapshot for dashboard header cards</summary>
        Task<SalesDashboardSummaryDto> GetDashboardSummaryAsync();

        // ─────────────────────────────────────────────
        // VALIDATION
        // ─────────────────────────────────────────────

        /// <summary>Verify an employee exists before assigning a sale to them</summary>
        Task<bool> EmployeeExistsAsync(int employeeId);
    }
}