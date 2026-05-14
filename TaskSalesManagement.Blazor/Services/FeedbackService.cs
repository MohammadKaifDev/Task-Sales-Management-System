// Services/FeedbackService.cs
// Full implementation - replaces placeholder

using TaskSalesManagement.Blazor.Helpers;
using TaskSalesManagement.Blazor.Models.Common;
using TaskSalesManagement.Blazor.Models.Feedback;
using TaskSalesManagement.Blazor.Services.Interfaces;

namespace TaskSalesManagement.Blazor.Services
{
    public class FeedbackService : IFeedbackService
    {
        private readonly HttpService _http;
        private readonly ILogger<FeedbackService> _logger;

        public FeedbackService(
            HttpService http,
            ILogger<FeedbackService> logger)
        {
            _http = http;
            _logger = logger;
        }

        // ─────────────────────────────────────────────
        // CREATE FEEDBACK
        // POST /api/feedback
        // ─────────────────────────────────────────────
        public async Task<ApiResponse<FeedbackResponse>> CreateFeedbackAsync(
            CreateFeedbackRequest request)
        {
            try
            {
                return await _http.PostAsync<FeedbackResponse>(
                    "feedback", request);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "CreateFeedbackAsync failed");
                return new ApiResponse<FeedbackResponse>
                {
                    Success = false,
                    Message = "Failed to submit feedback."
                };
            }
        }

        // ─────────────────────────────────────────────
        // GET ALL FEEDBACK (Admin)
        // GET /api/feedback
        // ─────────────────────────────────────────────
        public async Task<ApiResponse<PagedResult<FeedbackResponse>>>
            GetAllFeedbackAsync(
                int pageNumber = 1,
                int pageSize = 20,
                string? category = null,
                bool? isReviewed = null)
        {
            try
            {
                var url = $"feedback?pageNumber={pageNumber}" +
                          $"&pageSize={pageSize}";

                if (!string.IsNullOrEmpty(category))
                    url += $"&category={Uri.EscapeDataString(category)}";

                if (isReviewed.HasValue)
                    url += $"&isReviewed={isReviewed.Value.ToString().ToLower()}";

                return await _http
                    .GetAsync<PagedResult<FeedbackResponse>>(url);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetAllFeedbackAsync failed");
                return new ApiResponse<PagedResult<FeedbackResponse>>
                {
                    Success = false,
                    Message = "Failed to load feedback."
                };
            }
        }

        // ─────────────────────────────────────────────
        // GET MY FEEDBACK
        // GET /api/feedback/my-feedback
        // ─────────────────────────────────────────────
        public async Task<ApiResponse<List<FeedbackResponse>>>
            GetMyFeedbackAsync()
        {
            try
            {
                return await _http
                    .GetAsync<List<FeedbackResponse>>("feedback/my-feedback");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetMyFeedbackAsync failed");
                return new ApiResponse<List<FeedbackResponse>>
                {
                    Success = false,
                    Message = "Failed to load your feedback."
                };
            }
        }

        // ─────────────────────────────────────────────
        // GET UNREVIEWED FEEDBACK (Admin)
        // GET /api/feedback/unreviewed
        // ─────────────────────────────────────────────
        public async Task<ApiResponse<List<FeedbackResponse>>>
            GetUnreviewedFeedbackAsync()
        {
            try
            {
                return await _http
                    .GetAsync<List<FeedbackResponse>>("feedback/unreviewed");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetUnreviewedFeedbackAsync failed");
                return new ApiResponse<List<FeedbackResponse>>
                {
                    Success = false,
                    Message = "Failed to load unreviewed feedback."
                };
            }
        }

        // ─────────────────────────────────────────────
        // GET FEEDBACK BY ID
        // GET /api/feedback/{id}
        // ─────────────────────────────────────────────
        public async Task<ApiResponse<FeedbackResponse>>
            GetFeedbackByIdAsync(string id)
        {
            try
            {
                return await _http
                    .GetAsync<FeedbackResponse>($"feedback/{id}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetFeedbackByIdAsync failed");
                return new ApiResponse<FeedbackResponse>
                {
                    Success = false,
                    Message = "Failed to load feedback."
                };
            }
        }

        // ─────────────────────────────────────────────
        // RESPOND TO FEEDBACK (Admin)
        // PATCH /api/feedback/{id}/respond
        // ─────────────────────────────────────────────
        public async Task<ApiResponse<object>> RespondToFeedbackAsync(
            string id, string adminResponse)
        {
            try
            {
                return await _http.PatchAsync(
                    $"feedback/{id}/respond",
                    new { AdminResponse = adminResponse });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "RespondToFeedbackAsync failed");
                return new ApiResponse<object>
                {
                    Success = false,
                    Message = "Failed to submit response."
                };
            }
        }

        // ─────────────────────────────────────────────
        // DELETE FEEDBACK (Admin)
        // DELETE /api/feedback/{id}
        // ─────────────────────────────────────────────
        public async Task<ApiResponse<object>> DeleteFeedbackAsync(string id)
        {
            try
            {
                return await _http.DeleteAsync($"feedback/{id}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "DeleteFeedbackAsync failed");
                return new ApiResponse<object>
                {
                    Success = false,
                    Message = "Failed to delete feedback."
                };
            }
        }
    }
}