// Controllers/SalesController.cs
// Handles all HTTP requests for Sales management and analytics.
// All responses use ApiResponse<T> wrapper for consistency.
// Delegates all business logic to ISaleService - controller stays thin.

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskSalesManagement.API.Common;
using TaskSalesManagement.API.DTOs.Sale;
using TaskSalesManagement.API.Interfaces;

namespace TaskSalesManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    [Authorize]  // ✅ All sales endpoints require a valid JWT
    public class SalesController : ControllerBase
    {
        private readonly ISaleService _saleService;

        public SalesController(ISaleService saleService)
        {
            _saleService = saleService;
        }

        // ═══════════════════════════════════════════════════════
        //  SECTION 1 – CORE CRUD ENDPOINTS
        // ═══════════════════════════════════════════════════════

        // ─────────────────────────────────────────────────────────
        // GET: api/sales?pageNumber=1&pageSize=10
        // Returns paginated list of all sales
        // ─────────────────────────────────────────────────────────
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<SaleResponseDto>>), 200)]
        public async Task<ActionResult<ApiResponse<PagedResult<SaleResponseDto>>>> GetAllSales(
            [FromQuery] PaginationParams pagination)
        {
            var result = await _saleService.GetAllSalesAsync(pagination);

            return Ok(ApiResponse<PagedResult<SaleResponseDto>>.SuccessResponse(
                result,
                $"Retrieved {result.TotalCount} sales " +
                $"(Page {result.PageNumber} of {result.TotalPages})"));
        }

        // ─────────────────────────────────────────────────────────
        // GET: api/sales/{id}
        // Returns a single sale record by ID
        // ─────────────────────────────────────────────────────────
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<SaleResponseDto>), 200)]
        [ProducesResponseType(typeof(ApiResponse<SaleResponseDto>), 404)]
        public async Task<ActionResult<ApiResponse<SaleResponseDto>>> GetSale(int id)
        {
            var sale = await _saleService.GetSaleByIdAsync(id);

            if (sale is null)
                return NotFound(ApiResponse<SaleResponseDto>.FailureResponse(
                    $"Sale with ID {id} was not found.", 404));

            return Ok(ApiResponse<SaleResponseDto>.SuccessResponse(sale));
        }

        // ─────────────────────────────────────────────────────────
        // POST: api/sales
        // Creates a new sale record
        // ─────────────────────────────────────────────────────────
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<SaleResponseDto>), 201)]
        [ProducesResponseType(typeof(ApiResponse<SaleResponseDto>), 400)]
        [ProducesResponseType(typeof(ApiResponse<SaleResponseDto>), 404)]
        public async Task<ActionResult<ApiResponse<SaleResponseDto>>> CreateSale(
            [FromBody] CreateSaleDto createDto)
        {
            // Step 1: Validate DTO annotations
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return BadRequest(ApiResponse<SaleResponseDto>.FailureResponse(
                    "Validation failed.", 400, errors));
            }

            // Step 2: Business rule - Employee must exist and be active
            if (!await _saleService.EmployeeExistsAsync(createDto.EmployeeId))
                return NotFound(ApiResponse<SaleResponseDto>.FailureResponse(
                    $"Active employee with ID {createDto.EmployeeId} was not found.", 404));

            var created = await _saleService.CreateSaleAsync(createDto);

            return CreatedAtAction(
                nameof(GetSale),
                new { id = created.SaleId },
                ApiResponse<SaleResponseDto>.SuccessResponse(
                    created, "Sale created successfully.", 201));
        }

        // ─────────────────────────────────────────────────────────
        // PUT: api/sales/{id}
        // Updates all fields of an existing sale
        // ─────────────────────────────────────────────────────────
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<SaleResponseDto>), 200)]
        [ProducesResponseType(typeof(ApiResponse<SaleResponseDto>), 404)]
        [ProducesResponseType(typeof(ApiResponse<SaleResponseDto>), 400)]
        public async Task<ActionResult<ApiResponse<SaleResponseDto>>> UpdateSale(
            int id, [FromBody] UpdateSaleDto updateDto)
        {
            // Step 1: Validate DTO annotations
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return BadRequest(ApiResponse<SaleResponseDto>.FailureResponse(
                    "Validation failed.", 400, errors));
            }

            // Step 2: Business rule - Employee must exist and be active
            if (!await _saleService.EmployeeExistsAsync(updateDto.EmployeeId))
                return NotFound(ApiResponse<SaleResponseDto>.FailureResponse(
                    $"Active employee with ID {updateDto.EmployeeId} was not found.", 404));

            var updated = await _saleService.UpdateSaleAsync(id, updateDto);

            if (updated is null)
                return NotFound(ApiResponse<SaleResponseDto>.FailureResponse(
                    $"Sale with ID {id} was not found.", 404));

            return Ok(ApiResponse<SaleResponseDto>.SuccessResponse(
                updated, "Sale updated successfully."));
        }

        // ─────────────────────────────────────────────────────────
        // PATCH: api/sales/{id}/status
        // Updates only the status of a sale record
        // ─────────────────────────────────────────────────────────
        [HttpPatch("{id:int}/status")]
        [ProducesResponseType(typeof(ApiResponse<SaleResponseDto>), 200)]
        [ProducesResponseType(typeof(ApiResponse<SaleResponseDto>), 404)]
        [ProducesResponseType(typeof(ApiResponse<SaleResponseDto>), 400)]
        public async Task<ActionResult<ApiResponse<SaleResponseDto>>> UpdateSaleStatus(
            int id, [FromBody] UpdateSaleStatusDto statusDto)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return BadRequest(ApiResponse<SaleResponseDto>.FailureResponse(
                    "Validation failed.", 400, errors));
            }

            var updated = await _saleService.UpdateSaleStatusAsync(id, statusDto.Status);

            if (updated is null)
                return NotFound(ApiResponse<SaleResponseDto>.FailureResponse(
                    $"Sale with ID {id} was not found.", 404));

            return Ok(ApiResponse<SaleResponseDto>.SuccessResponse(
                updated, $"Sale status updated to '{statusDto.Status}'."));
        }

        // ─────────────────────────────────────────────────────────
        // DELETE: api/sales/{id}
        // Permanently removes a sale record
        // ─────────────────────────────────────────────────────────
        [HttpDelete("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse), 204)]
        [ProducesResponseType(typeof(ApiResponse), 404)]
        public async Task<ActionResult<ApiResponse>> DeleteSale(int id)
        {
            var result = await _saleService.DeleteSaleAsync(id);

            if (!result)
                return NotFound(ApiResponse.FailureResponse(
                    $"Sale with ID {id} was not found.", 404));

            return NoContent(); // 204 - standard response for successful DELETE
        }

        // ═══════════════════════════════════════════════════════
        //  SECTION 2 – FILTER ENDPOINTS
        // ═══════════════════════════════════════════════════════

        // ─────────────────────────────────────────────────────────
        // GET: api/sales/by-employee/{employeeId}
        // Returns all sales made by a specific employee
        // ─────────────────────────────────────────────────────────
        [HttpGet("by-employee/{employeeId:int}")]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<SaleResponseDto>>), 200)]
        public async Task<ActionResult<ApiResponse<IEnumerable<SaleResponseDto>>>> GetSalesByEmployee(
            int employeeId)
        {
            // Verify employee exists before querying
            if (!await _saleService.EmployeeExistsAsync(employeeId))
                return NotFound(ApiResponse<IEnumerable<SaleResponseDto>>.FailureResponse(
                    $"Active employee with ID {employeeId} was not found.", 404));

            var sales = await _saleService.GetSalesByEmployeeAsync(employeeId);

            return Ok(ApiResponse<IEnumerable<SaleResponseDto>>.SuccessResponse(
                sales, $"Sales for Employee ID {employeeId} retrieved successfully."));
        }

        // ─────────────────────────────────────────────────────────
        // GET: api/sales/by-status/{status}
        // Returns all sales with a specific status
        // ─────────────────────────────────────────────────────────
        [HttpGet("by-status/{status}")]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<SaleResponseDto>>), 200)]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<SaleResponseDto>>), 400)]
        public async Task<ActionResult<ApiResponse<IEnumerable<SaleResponseDto>>>> GetSalesByStatus(
            string status)
        {
            var allowedStatuses = new[]
            {
                "Pending", "Confirmed", "Shipped",
                "Delivered", "Cancelled", "Refunded"
            };

            if (!allowedStatuses.Contains(status, StringComparer.OrdinalIgnoreCase))
                return BadRequest(ApiResponse<IEnumerable<SaleResponseDto>>.FailureResponse(
                    "Status must be: Pending, Confirmed, Shipped, Delivered, Cancelled, or Refunded.",
                    400));

            var sales = await _saleService.GetSalesByStatusAsync(status);

            return Ok(ApiResponse<IEnumerable<SaleResponseDto>>.SuccessResponse(
                sales, $"Sales with status '{status}' retrieved successfully."));
        }

        // ─────────────────────────────────────────────────────────
        // GET: api/sales/by-date-range?startDate=2024-01-01&endDate=2024-12-31
        // Returns all sales within a specified date range
        // ─────────────────────────────────────────────────────────
        [HttpGet("by-date-range")]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<SaleResponseDto>>), 200)]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<SaleResponseDto>>), 400)]
        public async Task<ActionResult<ApiResponse<IEnumerable<SaleResponseDto>>>> GetSalesByDateRange(
            [FromQuery] DateTime startDate,
            [FromQuery] DateTime endDate)
        {
            // Business rule: startDate cannot be after endDate
            if (startDate > endDate)
                return BadRequest(ApiResponse<IEnumerable<SaleResponseDto>>.FailureResponse(
                    "Start date cannot be later than end date.", 400));

            var sales = await _saleService.GetSalesByDateRangeAsync(startDate, endDate);

            return Ok(ApiResponse<IEnumerable<SaleResponseDto>>.SuccessResponse(
                sales,
                $"Sales from {startDate:yyyy-MM-dd} to {endDate:yyyy-MM-dd} retrieved."));
        }

        // ═══════════════════════════════════════════════════════
        //  SECTION 3 – ANALYTICS ENDPOINTS
        // ═══════════════════════════════════════════════════════

        // ─────────────────────────────────────────────────────────
        // GET: api/sales/analytics/monthly-summary?year=2024
        // Monthly revenue breakdown for trend charts
        // ─────────────────────────────────────────────────────────
        [HttpGet("analytics/monthly-summary")]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<MonthlySalesSummaryDto>>), 200)]
        public async Task<ActionResult<ApiResponse<IEnumerable<MonthlySalesSummaryDto>>>>
            GetMonthlySalesSummary([FromQuery] int year = 0)
        {
            // Default to current year if no year provided
            if (year == 0) year = DateTime.UtcNow.Year;

            var summary = await _saleService.GetMonthlySalesSummaryAsync(year);

            return Ok(ApiResponse<IEnumerable<MonthlySalesSummaryDto>>.SuccessResponse(
                summary, $"Monthly sales summary for {year} retrieved successfully."));
        }

        // ─────────────────────────────────────────────────────────
        // GET: api/sales/analytics/employee-performance
        // Employee leaderboard ranked by total revenue
        // ─────────────────────────────────────────────────────────
        [HttpGet("analytics/employee-performance")]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<EmployeeSalesPerformanceDto>>), 200)]
        public async Task<ActionResult<ApiResponse<IEnumerable<EmployeeSalesPerformanceDto>>>>
            GetEmployeeSalesPerformance()
        {
            var performance = await _saleService.GetEmployeeSalesPerformanceAsync();

            return Ok(ApiResponse<IEnumerable<EmployeeSalesPerformanceDto>>.SuccessResponse(
                performance, "Employee sales performance retrieved successfully."));
        }

        // ─────────────────────────────────────────────────────────
        // GET: api/sales/analytics/top-products?topCount=5
        // Top N products ranked by total revenue
        // ─────────────────────────────────────────────────────────
        [HttpGet("analytics/top-products")]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<TopProductDto>>), 200)]
        public async Task<ActionResult<ApiResponse<IEnumerable<TopProductDto>>>>
            GetTopProducts([FromQuery] int topCount = 5)
        {
            if (topCount < 1 || topCount > 50)
                return BadRequest(ApiResponse<IEnumerable<TopProductDto>>.FailureResponse(
                    "topCount must be between 1 and 50.", 400));

            var products = await _saleService.GetTopProductsAsync(topCount);

            return Ok(ApiResponse<IEnumerable<TopProductDto>>.SuccessResponse(
                products, $"Top {topCount} products retrieved successfully."));
        }

        // ─────────────────────────────────────────────────────────
        // GET: api/sales/analytics/dashboard-summary
        // KPI snapshot for dashboard header cards
        // ─────────────────────────────────────────────────────────
        [HttpGet("analytics/dashboard-summary")]
        [ProducesResponseType(typeof(ApiResponse<SalesDashboardSummaryDto>), 200)]
        public async Task<ActionResult<ApiResponse<SalesDashboardSummaryDto>>>
            GetDashboardSummary()
        {
            var summary = await _saleService.GetDashboardSummaryAsync();

            return Ok(ApiResponse<SalesDashboardSummaryDto>.SuccessResponse(
                summary, "Dashboard summary retrieved successfully."));
        }
    }
}