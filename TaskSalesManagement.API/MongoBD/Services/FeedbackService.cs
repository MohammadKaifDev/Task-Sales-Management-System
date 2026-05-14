// MongoDB/Services/FeedbackService.cs
// Full implementation of feedback operations.
// Auto-classifies sentiment based on rating or message keywords.

using MongoDB.Driver;
using TaskSalesManagement.API.MongoDB.Context;
using TaskSalesManagement.API.MongoDB.Interfaces;
using TaskSalesManagement.API.MongoDB.Models;

namespace TaskSalesManagement.API.MongoDB.Services
{
    public class FeedbackService : IFeedbackService
    {
        private readonly MongoDbContext _mongo;
        private readonly ILogger<FeedbackService> _logger;

        public FeedbackService(
            MongoDbContext mongo,
            ILogger<FeedbackService> logger)
        {
            _mongo = mongo;
            _logger = logger;
        }

        // ─────────────────────────────────────────────
        // CREATE FEEDBACK
        // ─────────────────────────────────────────────
        public async Task<Feedback> CreateFeedbackAsync(Feedback feedback)
        {
            // Auto-classify sentiment before saving
            feedback.Sentiment = ClassifySentiment(feedback.Rating, feedback.Message);
            feedback.CreatedDate = DateTime.UtcNow;

            await _mongo.Feedback.InsertOneAsync(feedback);

            // MongoDB populates Id field after insert
            return feedback;
        }

        // ─────────────────────────────────────────────
        // ADMIN RESPONDS TO FEEDBACK
        // ─────────────────────────────────────────────
        public async Task<bool> RespondToFeedbackAsync(
            string feedbackId,
            string adminResponse)
        {
            var filter = Builders<Feedback>.Filter.Eq(x => x.Id, feedbackId);

            var update = Builders<Feedback>.Update
                .Set(x => x.AdminResponse, adminResponse)
                .Set(x => x.IsReviewed, true)
                .Set(x => x.ReviewedAt, DateTime.UtcNow)
                .Set(x => x.UpdatedDate, DateTime.UtcNow);

            var result = await _mongo.Feedback.UpdateOneAsync(filter, update);
            return result.ModifiedCount > 0;
        }

        // ─────────────────────────────────────────────
        // DELETE FEEDBACK
        // ─────────────────────────────────────────────
        public async Task<bool> DeleteFeedbackAsync(string feedbackId)
        {
            var filter = Builders<Feedback>.Filter.Eq(x => x.Id, feedbackId);
            var result = await _mongo.Feedback.DeleteOneAsync(filter);
            return result.DeletedCount > 0;
        }

        // ─────────────────────────────────────────────
        // GET ALL FEEDBACK (paginated + filtered)
        // ─────────────────────────────────────────────
        public async Task<(IEnumerable<Feedback> Items, long TotalCount)>
            GetAllFeedbackAsync(
                int pageNumber = 1,
                int pageSize = 20,
                string? category = null,
                bool? isReviewed = null,
                string? sentiment = null)
        {
            var fb = Builders<Feedback>.Filter;
            var filter = fb.Empty;

            if (!string.IsNullOrEmpty(category))
                filter &= fb.Eq(x => x.Category, category);

            if (isReviewed.HasValue)
                filter &= fb.Eq(x => x.IsReviewed, isReviewed.Value);

            if (!string.IsNullOrEmpty(sentiment))
                filter &= fb.Eq(x => x.Sentiment, sentiment);

            var totalCount = await _mongo.Feedback.CountDocumentsAsync(filter);

            var items = await _mongo.Feedback
                .Find(filter)
                .Sort(Builders<Feedback>.Sort.Descending(x => x.CreatedDate))
                .Skip((pageNumber - 1) * pageSize)
                .Limit(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }

        // ─────────────────────────────────────────────
        // GET FEEDBACK BY ID
        // ─────────────────────────────────────────────
        public async Task<Feedback?> GetFeedbackByIdAsync(string feedbackId)
        {
            return await _mongo.Feedback
                .Find(x => x.Id == feedbackId)
                .FirstOrDefaultAsync();
        }

        // ─────────────────────────────────────────────
        // GET FEEDBACK BY USER
        // ─────────────────────────────────────────────
        public async Task<IEnumerable<Feedback>> GetFeedbackByUserAsync(string userId)
        {
            return await _mongo.Feedback
                .Find(x => x.UserId == userId)
                .Sort(Builders<Feedback>.Sort.Descending(x => x.CreatedDate))
                .ToListAsync();
        }

        // ─────────────────────────────────────────────
        // GET UNREVIEWED FEEDBACK
        // ─────────────────────────────────────────────
        public async Task<IEnumerable<Feedback>> GetUnreviewedFeedbackAsync()
        {
            return await _mongo.Feedback
                .Find(x => x.IsReviewed == false)
                .Sort(Builders<Feedback>.Sort.Ascending(x => x.CreatedDate))
                .ToListAsync();
        }

        // ─────────────────────────────────────────────
        // GET AVERAGE RATING
        // ─────────────────────────────────────────────
        public async Task<double> GetAverageRatingAsync()
        {
            var ratedFeedback = await _mongo.Feedback
                .Find(x => x.Rating != null)
                .ToListAsync();

            if (!ratedFeedback.Any()) return 0;

            return Math.Round(ratedFeedback.Average(x => x.Rating!.Value), 2);
        }

        // ─────────────────────────────────────────────
        // PRIVATE: SENTIMENT CLASSIFIER
        // ─────────────────────────────────────────────
        private static string ClassifySentiment(int? rating, string message)
        {
            if (rating.HasValue)
            {
                return rating.Value switch
                {
                    >= 4 => "Positive",
                    3 => "Neutral",
                    _ => "Negative"
                };
            }

            var lower = message.ToLower();
            var positive = new[] { "great", "excellent", "love", "amazing", "good", "helpful" };
            var negative = new[] { "bad", "terrible", "awful", "hate", "poor", "broken" };

            if (positive.Any(k => lower.Contains(k))) return "Positive";
            if (negative.Any(k => lower.Contains(k))) return "Negative";

            return "Neutral";
        }
    }
}