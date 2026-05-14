// Services/SaleService.cs
// Contains all business logic for Sales operations and analytics.
// TotalAmount is always calculated here - never trusted from client input.
// Uses EF Core LINQ for all analytics queries - no raw SQL needed.

using Microsoft.EntityFrameworkCore;
using TaskSalesManagement.API.Common;
using TaskSalesManagement.API.Data;
using TaskSalesManagement.API.DTOs.Sale;
using TaskSalesManagement.API.Interfaces;
using TaskSalesManagement.API.Models;

namespace TaskSalesManagement.API.Services
{
    public class SaleService : ISaleService
    {
        private readonly AppDbContext _context;

        // AppDbContext injected via Dependency Injection
        public SaleService(AppDbContext context)
        {
            _context = context;
        }

        // ─────────────────────────────────────────────
        // GET ALL SALES WITH PAGINATION
        // ─────────────────────────────────────────────
        public async Task<PagedResult<SaleResponseDto>> GetAllSalesAsync(
            PaginationParams pagination)
        {
            var query = _context.Sales
                .Include(s => s.Employee)      // Load Employee navigation property
                .OrderByDescending(s => s.SaleDate)
.ThenByDescending(s => s.SaleId)
                .AsQueryable();

            // Get total count BEFORE applying pagination
            var totalCount = await query.CountAsync();

            // Apply pagination using Skip/Take
            var sales = await query
                .Skip((pagination.PageNumber - 1) * pagination.PageSize)
                .Take(pagination.PageSize)
                .ToListAsync();

            var saleDtos = sales.Select(MapToResponseDto);

            return PagedResult<SaleResponseDto>.Create(
                saleDtos, totalCount, pagination.PageNumber, pagination.PageSize);
        }

        // ─────────────────────────────────────────────
        // GET SALE BY ID
        // ─────────────────────────────────────────────
        public async Task<SaleResponseDto?> GetSaleByIdAsync(int id)
        {
            var sale = await _context.Sales
                .Include(s => s.Employee)
                .FirstOrDefaultAsync(s => s.SaleId == id);

            return sale is null ? null : MapToResponseDto(sale);
        }

        // ─────────────────────────────────────────────
        // GET SALES BY EMPLOYEE
        // ─────────────────────────────────────────────
        public async Task<IEnumerable<SaleResponseDto>> GetSalesByEmployeeAsync(
            int employeeId)
        {
            var sales = await _context.Sales
                .Include(s => s.Employee)
                .Where(s => s.EmployeeId == employeeId)
                .OrderByDescending(s => s.SaleDate)
.ThenByDescending(s => s.SaleId)
                .ToListAsync();

            return sales.Select(MapToResponseDto);
        }

        // ─────────────────────────────────────────────
        // GET SALES BY STATUS
        // ─────────────────────────────────────────────
        public async Task<IEnumerable<SaleResponseDto>> GetSalesByStatusAsync(
            string status)
        {
            var sales = await _context.Sales
                .Include(s => s.Employee)
                .Where(s => s.Status.ToLower() == status.ToLower())
                .OrderByDescending(s => s.SaleDate)
.ThenByDescending(s => s.SaleId)
                .ToListAsync();

            return sales.Select(MapToResponseDto);
        }

        // ─────────────────────────────────────────────
        // GET SALES BY DATE RANGE
        // ─────────────────────────────────────────────
        public async Task<IEnumerable<SaleResponseDto>> GetSalesByDateRangeAsync(
            DateTime startDate, DateTime endDate)
        {
            // Normalize endDate to end of day so full day is included
            var endOfDay = endDate.Date.AddDays(1).AddTicks(-1);

            var sales = await _context.Sales
                .Include(s => s.Employee)
                .Where(s => s.SaleDate >= startDate.Date && s.SaleDate <= endOfDay)
                .OrderByDescending(s => s.SaleDate)
.ThenByDescending(s => s.SaleId)
                .ToListAsync();

            return sales.Select(MapToResponseDto);
        }

        // ─────────────────────────────────────────────
        // CREATE SALE
        // TotalAmount is always calculated here - never from client
        // ─────────────────────────────────────────────
        public async Task<SaleResponseDto> CreateSaleAsync(CreateSaleDto createDto)
        {
            // Business rule: Calculate total server-side
            var totalAmount = CalculateTotalAmount(
                createDto.Quantity,
                createDto.UnitPrice,
                createDto.DiscountPercent);

            var sale = new Sale
            {
                ProductName = createDto.ProductName,
                Category = createDto.Category,
                ProductCode = createDto.ProductCode,
                Quantity = createDto.Quantity,
                UnitPrice = createDto.UnitPrice,
                DiscountPercent = createDto.DiscountPercent,
                TotalAmount = totalAmount,
                Status = "Pending",       // Always starts as Pending
                SaleChannel = createDto.SaleChannel,
                CustomerName = createDto.CustomerName,
                CustomerEmail = createDto.CustomerEmail?.ToLower().Trim(),
                Region = createDto.Region,
                Notes = createDto.Notes,
                SaleDate = createDto.SaleDate,
                EmployeeId = createDto.EmployeeId,
                CreatedDate = DateTime.UtcNow
            };

            _context.Sales.Add(sale);
            await _context.SaveChangesAsync();

            // Reload with Employee navigation property for the response
            await _context.Entry(sale)
                .Reference(s => s.Employee)
                .LoadAsync();

            return MapToResponseDto(sale);
        }

        // ─────────────────────────────────────────────
        // UPDATE SALE
        // ─────────────────────────────────────────────
        public async Task<SaleResponseDto?> UpdateSaleAsync(int id, UpdateSaleDto updateDto)
        {
            var sale = await _context.Sales
                .Include(s => s.Employee)
                .FirstOrDefaultAsync(s => s.SaleId == id);

            if (sale is null) return null;

            // Recalculate total in case quantity, price, or discount changed
            var totalAmount = CalculateTotalAmount(
                updateDto.Quantity,
                updateDto.UnitPrice,
                updateDto.DiscountPercent);

            // Apply all updates
            sale.ProductName = updateDto.ProductName;
            sale.Category = updateDto.Category;
            sale.ProductCode = updateDto.ProductCode;
            sale.Quantity = updateDto.Quantity;
            sale.UnitPrice = updateDto.UnitPrice;
            sale.DiscountPercent = updateDto.DiscountPercent;
            sale.TotalAmount = totalAmount;
            sale.Status = updateDto.Status;
            sale.SaleChannel = updateDto.SaleChannel;
            sale.CustomerName = updateDto.CustomerName;
            sale.CustomerEmail = updateDto.CustomerEmail?.ToLower().Trim();
            sale.Region = updateDto.Region;
            sale.Notes = updateDto.Notes;
            sale.SaleDate = updateDto.SaleDate;
            sale.EmployeeId = updateDto.EmployeeId;
            sale.LastModifiedDate = DateTime.UtcNow; // Audit trail

            await _context.SaveChangesAsync();

            // Reload employee if EmployeeId was changed
            await _context.Entry(sale)
                .Reference(s => s.Employee)
                .LoadAsync();

            return MapToResponseDto(sale);
        }

        // ─────────────────────────────────────────────
        // UPDATE SALE STATUS ONLY (PATCH)
        // ─────────────────────────────────────────────
        public async Task<SaleResponseDto?> UpdateSaleStatusAsync(int id, string status)
        {
            var sale = await _context.Sales
                .Include(s => s.Employee)
                .FirstOrDefaultAsync(s => s.SaleId == id);

            if (sale is null) return null;

            sale.Status = status;
            sale.LastModifiedDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return MapToResponseDto(sale);
        }

        // ─────────────────────────────────────────────
        // DELETE SALE
        // ─────────────────────────────────────────────
        public async Task<bool> DeleteSaleAsync(int id)
        {
            var sale = await _context.Sales.FindAsync(id);
            if (sale is null) return false;

            _context.Sales.Remove(sale);
            await _context.SaveChangesAsync();
            return true;
        }

        // ─────────────────────────────────────────────
        // ANALYTICS: MONTHLY SALES SUMMARY
        // Groups revenue and order count by month for a given year
        // ─────────────────────────────────────────────
        public async Task<IEnumerable<MonthlySalesSummaryDto>> GetMonthlySalesSummaryAsync(
            int year)
        {
            // Advanced LINQ group-by query for monthly analytics
            var result = await _context.Sales
                .Where(s => s.SaleDate.Year == year
                         && s.Status != "Cancelled"
                         && s.Status != "Refunded")
                .GroupBy(s => new { s.SaleDate.Year, s.SaleDate.Month })
                .Select(g => new MonthlySalesSummaryDto
                {
                    Year = g.Key.Year,
                    Month = g.Key.Month,
                    TotalOrders = g.Count(),
                    TotalRevenue = g.Sum(s => s.TotalAmount),
                    AverageOrderValue = g.Average(s => s.TotalAmount)
                })
                .OrderBy(r => r.Month)
                .ToListAsync();

            return result;
        }

        // ─────────────────────────────────────────────
        // ANALYTICS: EMPLOYEE SALES PERFORMANCE
        // Leaderboard ranked by total revenue per employee
        // ─────────────────────────────────────────────
        public async Task<IEnumerable<EmployeeSalesPerformanceDto>> GetEmployeeSalesPerformanceAsync()
        {
            var result = await _context.Sales
                .Include(s => s.Employee)
                .Where(s => s.Status != "Cancelled" && s.Status != "Refunded")
                .GroupBy(s => new
                {
                    s.EmployeeId,
                    s.Employee!.Name,
                    s.Employee.Department
                })
                .Select(g => new EmployeeSalesPerformanceDto
                {
                    EmployeeId = g.Key.EmployeeId,
                    EmployeeName = g.Key.Name,
                    Department = g.Key.Department,
                    TotalSales = g.Count(),
                    TotalRevenue = g.Sum(s => s.TotalAmount),
                    AverageSaleValue = g.Average(s => s.TotalAmount)
                })
                .OrderByDescending(r => r.TotalRevenue) // Ranked highest first
                .ToListAsync();

            return result;
        }

        // ─────────────────────────────────────────────
        // ANALYTICS: TOP PRODUCTS
        // Ranked by total revenue generated
        // ─────────────────────────────────────────────
        public async Task<IEnumerable<TopProductDto>> GetTopProductsAsync(int topCount = 5)
        {
            var result = await _context.Sales
                .Where(s => s.Status != "Cancelled" && s.Status != "Refunded")
                .GroupBy(s => new { s.ProductName, s.Category })
                .Select(g => new TopProductDto
                {
                    ProductName = g.Key.ProductName,
                    Category = g.Key.Category,
                    TotalUnitsSold = g.Sum(s => s.Quantity),
                    TotalRevenue = g.Sum(s => s.TotalAmount)
                })
                .OrderByDescending(r => r.TotalRevenue)
                .Take(topCount)
                .ToListAsync();

            return result;
        }

        // ─────────────────────────────────────────────
        // ANALYTICS: DASHBOARD SUMMARY
        // KPI cards: total revenue, orders, avg order, units sold
        // ─────────────────────────────────────────────
        public async Task<SalesDashboardSummaryDto> GetDashboardSummaryAsync()
        {
            // ── SALES queries ─────────────────────────
            var totalRevenue = await _context.Sales
                .Where(s => s.Status != "Cancelled"
                         && s.Status != "Refunded")
                .SumAsync(s => (decimal?)s.TotalAmount) ?? 0m;

            var totalOrders = await _context.Sales
                .CountAsync(s => s.Status != "Cancelled"
                              && s.Status != "Refunded");

            var totalUnitsSold = await _context.Sales
                .Where(s => s.Status != "Cancelled"
                         && s.Status != "Refunded")
                .SumAsync(s => (int?)s.Quantity) ?? 0;

            var salesByStatus = await _context.Sales
                .GroupBy(s => s.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToListAsync();

            // ── EMPLOYEE queries ──────────────────────
            var totalEmployees = await _context.Employees
                .CountAsync();

            var activeEmployees = await _context.Employees
                .CountAsync(e => e.IsActive);

            // ── TASK queries ──────────────────────────
            var totalTasks = await _context.Tasks
                .CountAsync();

            var tasksByStatus = await _context.Tasks
                .GroupBy(t => t.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToListAsync();

            // ── Build task counts from grouped result ─
            var pendingTasks = tasksByStatus
                .FirstOrDefault(t => t.Status == "Pending")?.Count ?? 0;
            var inProgressTasks = tasksByStatus
                .FirstOrDefault(t => t.Status == "InProgress")?.Count ?? 0;
            var completedTasks = tasksByStatus
                .FirstOrDefault(t => t.Status == "Completed")?.Count ?? 0;
            var cancelledTasks = tasksByStatus
                .FirstOrDefault(t => t.Status == "Cancelled")?.Count ?? 0;

            // ── Average order value ───────────────────
            var avgOrderValue = totalOrders > 0
                ? Math.Round(totalRevenue / totalOrders, 2)
                : 0m;

            return new SalesDashboardSummaryDto
            {
                // Sales
                TotalRevenue = Math.Round(totalRevenue, 2),
                TotalOrders = totalOrders,
                AverageOrderValue = avgOrderValue,
                TotalUnitsSold = totalUnitsSold,
                SalesByStatus = salesByStatus
                    .ToDictionary(x => x.Status, x => x.Count),

                // Employees
                TotalEmployees = totalEmployees,
                ActiveEmployees = activeEmployees,

                // Tasks
                TotalTasks = totalTasks,
                PendingTasks = pendingTasks,
                InProgressTasks = inProgressTasks,
                CompletedTasks = completedTasks,
                CancelledTasks = cancelledTasks,
            };
        }

        // ─────────────────────────────────────────────
        // VALIDATION: EMPLOYEE EXISTS CHECK
        // ─────────────────────────────────────────────
        public async Task<bool> EmployeeExistsAsync(int employeeId)
        {
            return await _context.Employees
                .AnyAsync(e => e.EmployeeId == employeeId && e.IsActive);
        }

        // ─────────────────────────────────────────────
        // PRIVATE: TOTAL AMOUNT CALCULATOR
        // Formula: (Qty × UnitPrice) - DiscountAmount
        // ─────────────────────────────────────────────
        private static decimal CalculateTotalAmount(
            int quantity, decimal unitPrice, decimal discountPercent)
        {
            var subtotal = quantity * unitPrice;
            var discountAmount = subtotal * (discountPercent / 100);
            return Math.Round(subtotal - discountAmount, 2);
        }

        // ─────────────────────────────────────────────
        // PRIVATE: MODEL → DTO MAPPER
        // ─────────────────────────────────────────────
        private static SaleResponseDto MapToResponseDto(Sale sale)
        {
            return new SaleResponseDto
            {
                SaleId = sale.SaleId,
                ProductName = sale.ProductName,
                Category = sale.Category,
                ProductCode = sale.ProductCode,
                Quantity = sale.Quantity,
                UnitPrice = sale.UnitPrice,
                DiscountPercent = sale.DiscountPercent,
                TotalAmount = sale.TotalAmount,
                Status = sale.Status,
                SaleChannel = sale.SaleChannel,
                CustomerName = sale.CustomerName,
                CustomerEmail = sale.CustomerEmail,
                Region = sale.Region,
                Notes = sale.Notes,
                SaleDate = sale.SaleDate,
                CreatedDate = sale.CreatedDate,
                LastModifiedDate = sale.LastModifiedDate,
                EmployeeId = sale.EmployeeId,
                EmployeeName = sale.Employee?.Name,
                EmployeeDepartment = sale.Employee?.Department
            };
        }
    }
}