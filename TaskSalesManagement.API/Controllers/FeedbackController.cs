// Controllers/FeedbackController.cs
// Any authenticated user can submit feedback.
// Only Admins can view all, respond to, or delete feedback.

using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskSalesManagement.API.Common;
using TaskSalesManagement.API.DTOs.MongoDB;
using TaskSalesManagement.API.MongoDB.Interfaces;
using TaskSalesManagement.API.MongoDB.Models;

namespace TaskSalesManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    [Authorize]
    public class FeedbackController : ControllerBase
    {
        private readonly IFeedbackService _feedbackService;
        private readonly IActivityLogService _logService;

        public FeedbackController(
            IFeedbackService feedbackService,
            IActivityLogService logService)
        {
            _feedbackService = feedbackService;
            _logService = logService;
        }

        // ─────────────────────────────────────────────────────────
        // POST: api/feedback   (Any authenticated user)
        // ─────────────────────────────────────────────────────────
        [HttpPost]
        public async Task<ActionResult<ApiResponse<FeedbackResponseDto>>> CreateFeedback(
            [FromBody] CreateFeedbackDto dto)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return BadRequest(ApiResponse<FeedbackResponseDto>.FailureResponse(
                    "Validation failed.", 400, errors));
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var userName = User.FindFirstValue(ClaimTypes.Name) ?? "Unknown";
            var email = User.FindFirstValue(ClaimTypes.Email);

            var feedback = new Feedback
            {
                UserId = userId,
                UserName = userName,
                Email = email,
                Category = dto.Category,
                Subject = dto.Subject,
                Message = dto.Message,
                RelatedEntityType = dto.RelatedEntityType,
                RelatedEntityId = dto.RelatedEntityId,
                Rating = dto.Rating
            };

            var created = await _feedbackService.CreateFeedbackAsync(feedback);

            await _logService.LogEntityActionAsync(
                action: "FeedbackSubmitted",
                module: "Feedback",
                userId: userId,
                userName: userName,
                entityType: "Feedback",
                entityId: created.Id ?? "",
                description: $"Feedback submitted: [{dto.Category}] {dto.Subject}");

            return CreatedAtAction(
                nameof(GetFeedbackById),
                new { id = created.Id },
                ApiResponse<FeedbackResponseDto>.SuccessResponse(
                    MapToDto(created), "Feedback submitted successfully.", 201));
        }

        // ─────────────────────────────────────────────────────────
        // GET: api/feedback    (Admin only)
        // ─────────────────────────────────────────────────────────
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<object>>> GetAllFeedback(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 20,
            [FromQuery] string? category = null,
            [FromQuery] bool? isReviewed = null,
            [FromQuery] string? sentiment = null)
        {
            var (items, totalCount) = await _feedbackService.GetAllFeedbackAsync(
                pageNumber, pageSize, category, isReviewed, sentiment);

            var avgRating = await _feedbackService.GetAverageRatingAsync();

            var result = new
            {
                Items = items.Select(MapToDto),
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize),
                AverageRating = avgRating
            };

            return Ok(ApiResponse<object>.SuccessResponse(
                result, $"Retrieved {totalCount} feedback entries."));
        }

        // ─────────────────────────────────────────────────────────
        // GET: api/feedback/{id}
        // ─────────────────────────────────────────────────────────
        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<FeedbackResponseDto>>> GetFeedbackById(
            string id)
        {
            var feedback = await _feedbackService.GetFeedbackByIdAsync(id);

            if (feedback is null)
                return NotFound(ApiResponse<FeedbackResponseDto>.FailureResponse(
                    $"Feedback '{id}' not found.", 404));

            return Ok(ApiResponse<FeedbackResponseDto>.SuccessResponse(MapToDto(feedback)));
        }

        // ─────────────────────────────────────────────────────────
        // GET: api/feedback/my-feedback
        // ─────────────────────────────────────────────────────────
        [HttpGet("my-feedback")]
        public async Task<ActionResult<ApiResponse<IEnumerable<FeedbackResponseDto>>>>
            GetMyFeedback()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var feedback = await _feedbackService.GetFeedbackByUserAsync(userId);

            return Ok(ApiResponse<IEnumerable<FeedbackResponseDto>>.SuccessResponse(
                feedback.Select(MapToDto),
                "Your feedback retrieved successfully."));
        }

        // ─────────────────────────────────────────────────────────
        // GET: api/feedback/unreviewed  (Admin only)
        // ─────────────────────────────────────────────────────────
        [HttpGet("unreviewed")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<IEnumerable<FeedbackResponseDto>>>>
            GetUnreviewedFeedback()
        {
            var feedback = await _feedbackService.GetUnreviewedFeedbackAsync();

            return Ok(ApiResponse<IEnumerable<FeedbackResponseDto>>.SuccessResponse(
                feedback.Select(MapToDto),
                "Unreviewed feedback retrieved successfully."));
        }

        // ─────────────────────────────────────────────────────────
        // PATCH: api/feedback/{id}/respond  (Admin only)
        // ─────────────────────────────────────────────────────────
        [HttpPatch("{id}/respond")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse>> RespondToFeedback(
            string id, [FromBody] RespondToFeedbackDto dto)
        {
            var result = await _feedbackService.RespondToFeedbackAsync(
                id, dto.AdminResponse);

            if (!result)
                return NotFound(ApiResponse.FailureResponse(
                    $"Feedback '{id}' not found.", 404));

            return Ok(ApiResponse.SuccessNoData("Response recorded successfully."));
        }

        // ─────────────────────────────────────────────────────────
        // DELETE: api/feedback/{id}  (Admin only)
        // ─────────────────────────────────────────────────────────
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse>> DeleteFeedback(string id)
        {
            var result = await _feedbackService.DeleteFeedbackAsync(id);

            if (!result)
                return NotFound(ApiResponse.FailureResponse(
                    $"Feedback '{id}' not found.", 404));

            return NoContent();
        }

        // ─────────────────────────────────────────────
        // MAPPER
        // ─────────────────────────────────────────────
        private static FeedbackResponseDto MapToDto(Feedback f) =>
            new()
            {
                Id = f.Id ?? string.Empty,
                UserId = f.UserId,
                UserName = f.UserName,
                Category = f.Category,
                Subject = f.Subject,
                Message = f.Message,
                RelatedEntityType = f.RelatedEntityType,
                RelatedEntityId = f.RelatedEntityId,
                Rating = f.Rating,
                Sentiment = f.Sentiment,
                IsReviewed = f.IsReviewed,
                AdminResponse = f.AdminResponse,
                ReviewedAt = f.ReviewedAt,
                CreatedDate = f.CreatedDate
            };
    }

    public class RespondToFeedbackDto
    {
        public string AdminResponse { get; set; } = string.Empty;
    }
}