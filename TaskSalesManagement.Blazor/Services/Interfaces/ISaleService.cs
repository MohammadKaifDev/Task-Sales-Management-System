// Services/Interfaces/ISaleService.cs
// Contract for all Sale API operations.

using TaskSalesManagement.Blazor.Models.Common;
using TaskSalesManagement.Blazor.Models.Sales;

namespace TaskSalesManagement.Blazor.Services.Interfaces
{
    public interface ISaleService
    {
        // GET /api/sales
        Task<ApiResponse<PagedResult<SaleResponse>>> GetSalesAsync(
            int pageNumber = 1,
            int pageSize = 20,
            string? status = null,
            int? employeeId = null,
            DateTime? fromDate = null,
            DateTime? toDate = null);

        // GET /api/sales/{id}
        Task<ApiResponse<SaleResponse>> GetSaleByIdAsync(int saleId);

        // POST /api/sales
        Task<ApiResponse<SaleResponse>> CreateSaleAsync(
            CreateSaleRequest request);

        // PUT /api/sales/{id}
        Task<ApiResponse<SaleResponse>> UpdateSaleAsync(
            int saleId, UpdateSaleRequest request);

        // PATCH /api/sales/{id}/status
        Task<ApiResponse<object>> UpdateSaleStatusAsync(
            int saleId, string status);

        // DELETE /api/sales/{id}
        Task<ApiResponse<object>> DeleteSaleAsync(int saleId);
    }
}