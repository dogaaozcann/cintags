using Cintags.API.DTOs.Review;
using Cintags.API.Models;
using Cintags.API.Repositories.Interfaces;
using Cintags.API.Services.Interfaces;

namespace Cintags.API.Services.Implementations
{
    public class ReviewService : IReviewService
    {
        private readonly IReviewRepository _reviewRepository;
        private readonly IFilmRepository _filmRepository;
        private readonly IUserRepository _userRepository;
        private readonly IReviewLikeRepository _reviewLikeRepository;
        private readonly ITagRepository _tagRepository;
        
        public ReviewService(
            IReviewRepository reviewRepository,
            IFilmRepository filmRepository,
            IUserRepository userRepository,
            IReviewLikeRepository reviewLikeRepository,
            ITagRepository tagRepository)
        {
            _reviewRepository = reviewRepository;
            _filmRepository = filmRepository;
            _userRepository = userRepository;
            _reviewLikeRepository = reviewLikeRepository;
            _tagRepository = tagRepository;
        }

        public async Task<ReviewDto?> GetReviewByIdAsync(Guid reviewId, Guid? currentUserId = null)
        {
            var review = await _reviewRepository.GetByIdAsync(reviewId);
            return review != null ? await MapToReviewDtoAsync(review, currentUserId) : null;
        }

        public async Task<List<ReviewDto>> GetReviewsByFilmIdAsync(Guid filmId, Guid? currentUserId = null)
        {
            var reviews = await _reviewRepository.GetByFilmIdAsync(filmId);
            return await MapToReviewDtosAsync(reviews, currentUserId);
        }

        public async Task<List<ReviewDto>> GetReviewsByUserIdAsync(Guid userId, Guid? currentUserId = null)
        {
            var reviews = await _reviewRepository.GetByUserIdAsync(userId);
            return await MapToReviewDtosAsync(reviews, currentUserId);
        }

        public async Task<List<ReviewDto>> GetAllReviewsAsync(int pageNumber = 1, int pageSize = 20, Guid? currentUserId = null)
        {
            var reviews = await _reviewRepository.GetAllAsync(pageNumber, pageSize);
            return await MapToReviewDtosAsync(reviews, currentUserId);
        }

        public async Task<ReviewDto> CreateReviewAsync(Guid userId, CreateReviewDto createReviewDto)
        {
            // Business Rule: One review per user per film
            var existingReview = await _reviewRepository.GetByUserAndFilmAsync(userId, createReviewDto.FilmId);
            if (existingReview != null)
            {
                throw new InvalidOperationException("You have already reviewed this film");
            }

            // Verify film exists
            var film = await _filmRepository.GetByIdAsync(createReviewDto.FilmId);
            if (film == null)
            {
                throw new InvalidOperationException("Film not found");
            }

            var review = new Review
            {
                ReviewId = Guid.NewGuid(),
                UserId = userId,
                FilmId = createReviewDto.FilmId,
                Rating = createReviewDto.Rating,
                ReviewText = createReviewDto.ReviewText,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            var createdReview = await _reviewRepository.CreateAsync(review);

            // Add tags to review
            if (createReviewDto.Tags != null && createReviewDto.Tags.Count > 0)
            {
                foreach (var tagName in createReviewDto.Tags)
                {
                    var tag = await _tagRepository.GetByNameAsync(tagName);
                    if (tag == null)
                    {
                        tag = await _tagRepository.CreateAsync(new Tag
                        {
                            TagId = Guid.NewGuid(),
                            TagName = tagName,
                            CreatedAt = DateTime.UtcNow
                        });
                    }
                    await _reviewRepository.AddTagToReviewAsync(createdReview.ReviewId, tag.TagId);
                }
            }

            // Business Rule: Update film's average rating
            await UpdateFilmAverageRatingAsync(createReviewDto.FilmId);

            return await MapToReviewDtoAsync(createdReview, userId);
        }

        public async Task<ReviewDto?> UpdateReviewAsync(Guid reviewId, Guid userId, UpdateReviewDto updateReviewDto)
        {
            var review = await _reviewRepository.GetByIdAsync(reviewId);
            if (review == null) return null;

            // Authorization: Only review owner can update
            if (review.UserId != userId)
            {
                throw new UnauthorizedAccessException("You can only update your own reviews");
            }

            if (updateReviewDto.Rating.HasValue)
                review.Rating = updateReviewDto.Rating.Value;
            if (updateReviewDto.ReviewText != null)
                review.ReviewText = updateReviewDto.ReviewText;

            review.UpdatedAt = DateTime.UtcNow;

            var updatedReview = await _reviewRepository.UpdateAsync(review);

            // Update tags if provided
            if (updateReviewDto.Tags != null)
            {
                // Get current tags
                var currentTags = await _reviewRepository.GetReviewTagsAsync(reviewId);
                
                // Remove tags that are not in the update
                foreach (var tagName in currentTags)
                {
                    if (!updateReviewDto.Tags.Contains(tagName))
                    {
                        var tag = await _tagRepository.GetByNameAsync(tagName);
                        if (tag != null)
                        {
                            await _reviewRepository.RemoveTagFromReviewAsync(reviewId, tag.TagId);
                        }
                    }
                }

                // Add new tags
                foreach (var tagName in updateReviewDto.Tags)
                {
                    if (!currentTags.Contains(tagName))
                    {
                        var tag = await _tagRepository.GetByNameAsync(tagName);
                        if (tag == null)
                        {
                            tag = await _tagRepository.CreateAsync(new Tag
                            {
                                TagId = Guid.NewGuid(),
                                TagName = tagName,
                                CreatedAt = DateTime.UtcNow
                            });
                        }
                        await _reviewRepository.AddTagToReviewAsync(reviewId, tag.TagId);
                    }
                }
            }

            // Business Rule: Update film's average rating
            await UpdateFilmAverageRatingAsync(review.FilmId);

            return await MapToReviewDtoAsync(updatedReview, userId);
        }

        public async Task<bool> DeleteReviewAsync(Guid reviewId, Guid userId)
        {
            var review = await _reviewRepository.GetByIdAsync(reviewId);
            if (review == null) return false;

            // Authorization: Only review owner can delete
            if (review.UserId != userId)
            {
                throw new UnauthorizedAccessException("You can only delete your own reviews");
            }

            var filmId = review.FilmId;
            var deleted = await _reviewRepository.DeleteAsync(reviewId);

            if (deleted)
            {
                // Business Rule: Update film's average rating
                await UpdateFilmAverageRatingAsync(filmId);
            }

            return deleted;
        }

        public async Task<bool> LikeReviewAsync(Guid reviewId, Guid userId)
        {
            var review = await _reviewRepository.GetByIdAsync(reviewId);
            if (review == null)
            {
                throw new InvalidOperationException("Review not found");
            }

            var existingLike = await _reviewLikeRepository.GetByReviewAndUserAsync(reviewId, userId);
            if (existingLike != null)
            {
                return false; // Already liked
            }

            await _reviewLikeRepository.CreateAsync(new ReviewLike
            {
                ReviewLikeId = Guid.NewGuid(),
                ReviewId = reviewId,
                UserId = userId
            });

            return true;
        }

        public async Task<bool> UnlikeReviewAsync(Guid reviewId, Guid userId)
        {
            return await _reviewLikeRepository.DeleteByReviewAndUserAsync(reviewId, userId);
        }

        // ✅ ADDED: Missing method from interface
        public async Task<List<ReviewDto>> GetTopReviewsByLikesAsync(int count, Guid? currentUserId)
        {
            var reviews = await _reviewRepository.GetTopReviewsByLikesAsync(count);
            return await MapToReviewDtosAsync(reviews, currentUserId);
        }

        // ✅ ADDED: Missing method from interface
        public async Task<List<ReviewDto>> GetLikedReviewsByUserAsync(Guid userId, Guid? currentUserId)
        {
            var reviews = await _reviewRepository.GetLikedReviewsByUserAsync(userId);
            return await MapToReviewDtosAsync(reviews, currentUserId);
        }

        private async Task UpdateFilmAverageRatingAsync(Guid filmId)
        {
            var averageRating = await _filmRepository.GetAverageRatingAsync(filmId);
            var film = await _filmRepository.GetByIdAsync(filmId);
            if (film != null)
            {
                film.AverageRating = (int)Math.Round(averageRating);
                await _filmRepository.UpdateAsync(film);
            }
        }

        private async Task<ReviewDto> MapToReviewDtoAsync(Review review, Guid? currentUserId)
        {
            var user = await _userRepository.GetByIdAsync(review.UserId);
            var film = await _filmRepository.GetByIdAsync(review.FilmId);
            var likeCount = await _reviewRepository.GetLikeCountAsync(review.ReviewId);
            var isLiked = currentUserId.HasValue && await _reviewRepository.IsLikedByUserAsync(review.ReviewId, currentUserId.Value);
            var tags = await _reviewRepository.GetReviewTagsAsync(review.ReviewId);

            return new ReviewDto
            {
                ReviewId = review.ReviewId,
                UserId = review.UserId,
                Username = user?.Username ?? "Unknown",
                FilmId = review.FilmId,
                FilmTitle = film?.Title ?? "Unknown",
                Rating = review.Rating,
                ReviewText = review.ReviewText ?? string.Empty,
                CreatedAt = review.CreatedAt,
                UpdatedAt = review.UpdatedAt,
                Tags = tags,
                LikeCount = likeCount,
                IsLikedByCurrentUser = isLiked
            };
        }

        private async Task<List<ReviewDto>> MapToReviewDtosAsync(List<Review> reviews, Guid? currentUserId)
        {
            var reviewDtos = new List<ReviewDto>();
            foreach (var review in reviews)
            {
                reviewDtos.Add(await MapToReviewDtoAsync(review, currentUserId));
            }
            return reviewDtos;
        }
    }
}