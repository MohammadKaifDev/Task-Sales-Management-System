// Services/SaleService.cs
// Calls backend /api/sales endpoints via HttpService.

using TaskSalesManagement.Blazor.Helpers;
using TaskSalesManagement.Blazor.Models.Common;
using TaskSalesManagement.Blazor.Models.Sales;
using TaskSalesManagement.Blazor.Services.Interfaces;

namespace TaskSalesManagement.Blazor.Services
{
    public class SaleService : ISaleService
    {
        private readonly HttpService _http;
        private readonly ILogger<SaleService> _logger;

        public SaleService(
            HttpService http,
            ILogger<SaleService> logger)
        {
            _http = http;
            _logger = logger;
        }

        // ─────────────────────────────────────────────
        // GET ALL SALES (paginated + filtered)
        // GET /api/sales
        // ─────────────────────────────────────────────
        public async Task<ApiResponse<PagedResult<SaleResponse>>> GetSalesAsync(
            int pageNumber = 1,
            int pageSize = 20,
            string? status = null,
            int? employeeId = null,
            DateTime? fromDate = null,
            DateTime? toDate = null)
        {
            try
            {
                var url = $"sales?pageNumber={pageNumber}" +
                          $"&pageSize={pageSize}";

                if (!string.IsNullOrEmpty(status))
                    url += $"&status={status}";

                if (employeeId.HasValue)
                    url += $"&employeeId={employeeId.Value}";

                if (fromDate.HasValue)
                    url += $"&startDate={fromDate.Value:yyyy-MM-dd}";

                if (toDate.HasValue)
                    url += $"&endDate={toDate.Value:yyyy-MM-dd}";

                return await _http.GetAsync<PagedResult<SaleResponse>>(url);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetSalesAsync failed");
                return new ApiResponse<PagedResult<SaleResponse>>
                {
                    Success = false,
                    Message = "Failed to load sales."
                };
            }
        }

        // ─────────────────────────────────────────────
        // GET SINGLE SALE
        // GET /api/sales/{id}
        // ─────────────────────────────────────────────
        public async Task<ApiResponse<SaleResponse>> GetSaleByIdAsync(
            int saleId)
        {
            try
            {
                return await _http.GetAsync<SaleResponse>($"sales/{saleId}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetSaleByIdAsync failed for {Id}", saleId);
                return new ApiResponse<SaleResponse>
                {
                    Success = false,
                    Message = "Failed to load sale."
                };
            }
        }

        // ─────────────────────────────────────────────
        // CREATE SALE
        // POST /api/sales
        // ─────────────────────────────────────────────
        public async Task<ApiResponse<SaleResponse>> CreateSaleAsync(
            CreateSaleRequest request)
        {
            try
            {
                return await _http.PostAsync<SaleResponse>("sales", request);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "CreateSaleAsync failed");
                return new ApiResponse<SaleResponse>
                {
                    Success = false,
                    Message = "Failed to create sale."
                };
            }
        }

        // ─────────────────────────────────────────────
        // UPDATE SALE
        // PUT /api/sales/{id}
        // ─────────────────────────────────────────────
        public async Task<ApiResponse<SaleResponse>> UpdateSaleAsync(
            int saleId, UpdateSaleRequest request)
        {
            try
            {
                return await _http.PutAsync<SaleResponse>(
                    $"sales/{saleId}", request);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "UpdateSaleAsync failed for {Id}", saleId);
                return new ApiResponse<SaleResponse>
                {
                    Success = false,
                    Message = "Failed to update sale."
                };
            }
        }

        // ─────────────────────────────────────────────
        // UPDATE STATUS
        // PATCH /api/sales/{id}/status
        // ─────────────────────────────────────────────
        public async Task<ApiResponse<object>> UpdateSaleStatusAsync(
            int saleId, string status)
        {
            try
            {
                return await _http.PatchAsync(
                    $"sales/{saleId}/status",
                    new { Status = status });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "UpdateSaleStatusAsync failed");
                return new ApiResponse<object>
                {
                    Success = false,
                    Message = "Failed to update sale status."
                };
            }
        }

        // ─────────────────────────────────────────────
        // DELETE SALE
        // DELETE /api/sales/{id}
        // ─────────────────────────────────────────────
        public async Task<ApiResponse<object>> DeleteSaleAsync(int saleId)
        {
            try
            {
                return await _http.DeleteAsync($"sales/{saleId}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "DeleteSaleAsync failed for {Id}", saleId);
                return new ApiResponse<object>
                {
                    Success = false,
                    Message = "Failed to delete sale."
                };
            }
        }
    }
}