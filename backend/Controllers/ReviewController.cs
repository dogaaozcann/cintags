using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Cintags.API.DTOs.Review;
using Cintags.API.Services.Interfaces;

namespace Cintags.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReviewController : ControllerBase
    {
        private readonly IReviewService _reviewService;

        public ReviewController(IReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        /// <summary>
        /// Get review by ID
        /// </summary>
        [HttpGet("{reviewId}")]
        [ProducesResponseType(typeof(ReviewDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetReviewById(Guid reviewId)
        {
            try
            {
                var currentUserId = GetCurrentUserId();
                var review = await _reviewService.GetReviewByIdAsync(reviewId, currentUserId);
                if (review == null)
                {
                    return NotFound(new { message = "Review not found" });
                }
                return Ok(review);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }

        /// <summary>
        /// Get reviews by film ID
        /// </summary>
        [HttpGet("film/{filmId}")]
        [ProducesResponseType(typeof(List<ReviewDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetReviewsByFilmId(Guid filmId)
        {
            try
            {
                var currentUserId = GetCurrentUserId();
                var reviews = await _reviewService.GetReviewsByFilmIdAsync(filmId, currentUserId);
                return Ok(reviews);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }

        /// <summary>
        /// Get reviews by user ID
        /// </summary>
        [HttpGet("user/{userId}")]
        [ProducesResponseType(typeof(List<ReviewDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetReviewsByUserId(Guid userId)
        {
            try
            {
                var currentUserId = GetCurrentUserId();
                var reviews = await _reviewService.GetReviewsByUserIdAsync(userId, currentUserId);
                return Ok(reviews);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }

        /// <summary>
        /// Get all reviews with pagination
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(List<ReviewDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllReviews([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20)
        {
            try
            {
                var currentUserId = GetCurrentUserId();
                var reviews = await _reviewService.GetAllReviewsAsync(pageNumber, pageSize, currentUserId);
                return Ok(reviews);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }

        /// <summary>
        /// Create a new review (requires authentication)
        /// </summary>
        [HttpPost]
        [Authorize]
        [ProducesResponseType(typeof(ReviewDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> CreateReview([FromBody] CreateReviewDto createReviewDto)
        {
            try
            {
                var userId = GetCurrentUserId() ?? throw new UnauthorizedAccessException("User not authenticated");
                var review = await _reviewService.CreateReviewAsync(userId, createReviewDto);
                return CreatedAtAction(nameof(GetReviewById), new { reviewId = review.ReviewId }, review);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }

        /// <summary>
        /// Update review (requires authentication and ownership)
        /// </summary>
        [HttpPut("{reviewId}")]
        [Authorize]
        [ProducesResponseType(typeof(ReviewDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> UpdateReview(Guid reviewId, [FromBody] UpdateReviewDto updateReviewDto)
        {
            try
            {
                var userId = GetCurrentUserId() ?? throw new UnauthorizedAccessException("User not authenticated");
                var review = await _reviewService.UpdateReviewAsync(reviewId, userId, updateReviewDto);
                if (review == null)
                {
                    return NotFound(new { message = "Review not found" });
                }
                return Ok(review);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }

        /// <summary>
        /// Delete review (requires authentication and ownership)
        /// </summary>
        [HttpDelete("{reviewId}")]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> DeleteReview(Guid reviewId)
        {
            try
            {
                var userId = GetCurrentUserId() ?? throw new UnauthorizedAccessException("User not authenticated");
                var deleted = await _reviewService.DeleteReviewAsync(reviewId, userId);
                if (!deleted)
                {
                    return NotFound(new { message = "Review not found" });
                }
                return Ok(new { message = "Review deleted successfully" });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }

        /// <summary>
        /// Like a review
        /// </summary>
        [HttpPost("{reviewId}/like")]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> LikeReview(Guid reviewId)
        {
            try
            {
                var userId = GetCurrentUserId() ?? throw new UnauthorizedAccessException("User not authenticated");
                var liked = await _reviewService.LikeReviewAsync(reviewId, userId);
                return Ok(new { message = liked ? "Review liked" : "Already liked" });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }

        /// <summary>
        /// Unlike a review
        /// </summary>
        [HttpDelete("{reviewId}/like")]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> UnlikeReview(Guid reviewId)
        {
            try
            {
                var userId = GetCurrentUserId() ?? throw new UnauthorizedAccessException("User not authenticated");
                var unliked = await _reviewService.UnlikeReviewAsync(reviewId, userId);
                return Ok(new { message = unliked ? "Review unliked" : "Not liked" });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }

        /// <summary>
        /// Get top reviews by like count
        /// </summary>
        [HttpGet("top")]
        [ProducesResponseType(typeof(List<ReviewDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetTopReviews([FromQuery] int count = 4)
        {
            try
            {
                var currentUserId = GetCurrentUserId();
                var reviews = await _reviewService.GetTopReviewsByLikesAsync(count, currentUserId);
                return Ok(reviews);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }

        /// <summary>
        /// Get reviews liked by a specific user
        /// </summary>
        [HttpGet("user/{userId}/liked")]
        [ProducesResponseType(typeof(List<ReviewDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetLikedReviewsByUser(Guid userId)
        {
            try
            {
                var currentUserId = GetCurrentUserId();
                var reviews = await _reviewService.GetLikedReviewsByUserAsync(userId, currentUserId);
                return Ok(reviews);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }

        private Guid? GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return string.IsNullOrEmpty(userIdClaim) ? null : Guid.Parse(userIdClaim);
        }
    }
}