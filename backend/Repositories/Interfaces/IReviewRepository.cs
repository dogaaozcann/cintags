using Cintags.API.Models;
using Cintags.Api.Models;

namespace Cintags.API.Repositories.Interfaces
{

    public interface IReviewRepository
    {
        Task<Review?> GetByIdAsync(Guid reviewId);
        Task<Review?> GetByUserAndFilmAsync(Guid userId, Guid filmId);
        Task<List<Review>> GetByFilmIdAsync(Guid filmId);
        Task<List<Review>> GetByUserIdAsync(Guid userId);
        Task<List<Review>> GetAllAsync(int pageNumber = 1, int pageSize = 20);
        Task<Review> CreateAsync(Review review);
        Task<Review> UpdateAsync(Review review);
        Task<bool> DeleteAsync(Guid reviewId);
        Task<int> GetLikeCountAsync(Guid reviewId);
        Task<bool> IsLikedByUserAsync(Guid reviewId, Guid userId);
    }
}