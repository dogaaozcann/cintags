using Cintags.API.DTOs.Auth;
using Cintags.API.DTOs.Film;
using Cintags.API.DTOs.Review;
using Cintags.API.DTOs.Tag;

namespace Cintags.API.Services.Interfaces
{
    public interface IReviewService
    {
        Task<ReviewDto?> GetReviewByIdAsync(Guid reviewId, Guid? currentUserId = null);
        Task<List<ReviewDto>> GetReviewsByFilmIdAsync(Guid filmId, Guid? currentUserId = null);
        Task<List<ReviewDto>> GetReviewsByUserIdAsync(Guid userId, Guid? currentUserId = null);
        Task<List<ReviewDto>> GetAllReviewsAsync(int pageNumber = 1, int pageSize = 20, Guid? currentUserId = null);
        Task<ReviewDto> CreateReviewAsync(Guid userId, CreateReviewDto createReviewDto);
        Task<ReviewDto?> UpdateReviewAsync(Guid reviewId, Guid userId, UpdateReviewDto updateReviewDto);
        Task<bool> DeleteReviewAsync(Guid reviewId, Guid userId);
        Task<bool> LikeReviewAsync(Guid reviewId, Guid userId);
        Task<bool> UnlikeReviewAsync(Guid reviewId, Guid userId);
        Task<List<ReviewDto>> GetTopReviewsByLikesAsync(int count, Guid? currentUserId);
        Task<List<ReviewDto>> GetLikedReviewsByUserAsync(Guid userId, Guid? currentUserId);
    }
}