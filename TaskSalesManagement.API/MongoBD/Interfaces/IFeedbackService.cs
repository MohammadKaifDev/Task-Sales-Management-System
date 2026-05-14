// MongoDB/Interfaces/IFeedbackService.cs
// Contract for all feedback CRUD and review operations.

using TaskSalesManagement.API.MongoDB.Models;

namespace TaskSalesManagement.API.MongoDB.Interfaces
{
    public interface IFeedbackService
    {
        // ─────────────────────────────────────────────
        // WRITE
        // ─────────────────────────────────────────────
        Task<Feedback> CreateFeedbackAsync(Feedback feedback);
        Task<bool> RespondToFeedbackAsync(string feedbackId, string adminResponse);
        Task<bool> DeleteFeedbackAsync(string feedbackId);

        // ─────────────────────────────────────────────
        // READ
        // ─────────────────────────────────────────────
        Task<(IEnumerable<Feedback> Items, long TotalCount)>
            GetAllFeedbackAsync(
                int pageNumber = 1,
                int pageSize = 20,
                string? category = null,
                bool? isReviewed = null,
                string? sentiment = null);

        Task<Feedback?> GetFeedbackByIdAsync(string feedbackId);
        Task<IEnumerable<Feedback>> GetFeedbackByUserAsync(string userId);
        Task<IEnumerable<Feedback>> GetUnreviewedFeedbackAsync();
        Task<double> GetAverageRatingAsync();
    }
}