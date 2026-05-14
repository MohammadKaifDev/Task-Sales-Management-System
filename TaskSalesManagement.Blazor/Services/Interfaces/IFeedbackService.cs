// Services/Interfaces/IFeedbackService.cs
// Full implementation - replaces placeholder

using TaskSalesManagement.Blazor.Models.Common;
using TaskSalesManagement.Blazor.Models.Feedback;

namespace TaskSalesManagement.Blazor.Services.Interfaces
{
    public interface IFeedbackService
    {
        // POST /api/feedback
        Task<ApiResponse<FeedbackResponse>> CreateFeedbackAsync(
            CreateFeedbackRequest request);

        // GET /api/feedback (Admin)
        Task<ApiResponse<PagedResult<FeedbackResponse>>> GetAllFeedbackAsync(
            int pageNumber = 1,
            int pageSize = 20,
            string? category = null,
            bool? isReviewed = null);

        // GET /api/feedback/my-feedback
        Task<ApiResponse<List<FeedbackResponse>>> GetMyFeedbackAsync();

        // GET /api/feedback/unreviewed (Admin)
        Task<ApiResponse<List<FeedbackResponse>>> GetUnreviewedFeedbackAsync();

        // GET /api/feedback/{id}
        Task<ApiResponse<FeedbackResponse>> GetFeedbackByIdAsync(string id);

        // PATCH /api/feedback/{id}/respond (Admin)
        Task<ApiResponse<object>> RespondToFeedbackAsync(
            string id, string adminResponse);

        // DELETE /api/feedback/{id} (Admin)
        Task<ApiResponse<object>> DeleteFeedbackAsync(string id);
    }
}