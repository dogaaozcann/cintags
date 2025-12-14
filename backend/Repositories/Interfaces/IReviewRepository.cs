using Cintags.API.Models;

namespace Cintags.API.Repositories.Interfaces
{
    public interface IReviewRepository
    {
        // Existing methods (keep all of these)
        Task<Review?> GetByIdAsync(Guid reviewId);
        Task<List<Review>> GetByFilmIdAsync(Guid filmId);
        Task<List<Review>> GetByUserIdAsync(Guid userId);
        Task<List<Review>> GetAllAsync(int pageNumber = 1, int pageSize = 20);
        Task<Review> CreateAsync(Review review);
        Task<Review> UpdateAsync(Review review);
        Task<bool> DeleteAsync(Guid reviewId);
        Task<Review?> GetByUserAndFilmAsync(Guid userId, Guid filmId);
        Task<int> GetLikeCountAsync(Guid reviewId);
        Task<bool> IsLikedByUserAsync(Guid reviewId, Guid userId);
        
        // NEW: Review tags
        Task<List<string>> GetReviewTagsAsync(Guid reviewId);
        Task AddTagToReviewAsync(Guid reviewId, Guid tagId);
        Task RemoveTagFromReviewAsync(Guid reviewId, Guid tagId);
        
        // NEW: Top reviews by likes
        Task<List<Review>> GetTopReviewsByLikesAsync(int count = 4);
        
        // NEW: Liked reviews by user
        Task<List<Review>> GetLikedReviewsByUserAsync(Guid userId);
    }
}