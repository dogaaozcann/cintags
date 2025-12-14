using Cintags.API.Models;
using Cintags.Api.Models;

namespace Cintags.API.Repositories.Interfaces
{
    public interface IReviewLikeRepository
    {
        Task<ReviewLike?> GetByIdAsync(Guid reviewLikeId);
        Task<ReviewLike?> GetByReviewAndUserAsync(Guid reviewId, Guid userId);
        Task<List<ReviewLike>> GetByReviewIdAsync(Guid reviewId);
        Task<List<ReviewLike>> GetByUserIdAsync(Guid userId);
        Task<ReviewLike> CreateAsync(ReviewLike reviewLike);
        Task<bool> DeleteAsync(Guid reviewLikeId);
        Task<bool> DeleteByReviewAndUserAsync(Guid reviewId, Guid userId);
    }
}