using Microsoft.EntityFrameworkCore;
using Cintags.API.Data;
using Cintags.API.Models;
using Cintags.API.Repositories.Interfaces;

namespace Cintags.API.Repositories.Implementations
{
    public class ReviewLikeRepository : IReviewLikeRepository
    {
        private readonly AppDbContext _context;

        public ReviewLikeRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ReviewLike?> GetByIdAsync(Guid reviewLikeId)
        {
            return await _context.ReviewLikes.FindAsync(reviewLikeId);
        }

        public async Task<ReviewLike?> GetByReviewAndUserAsync(Guid reviewId, Guid userId)
        {
            return await _context.ReviewLikes
                .FirstOrDefaultAsync(rl => rl.ReviewId == reviewId && rl.UserId == userId);
        }

        public async Task<List<ReviewLike>> GetByReviewIdAsync(Guid reviewId)
        {
            return await _context.ReviewLikes
                .Where(rl => rl.ReviewId == reviewId)
                .ToListAsync();
        }

        public async Task<List<ReviewLike>> GetByUserIdAsync(Guid userId)
        {
            return await _context.ReviewLikes
                .Where(rl => rl.UserId == userId)
                .ToListAsync();
        }

        public async Task<ReviewLike> CreateAsync(ReviewLike reviewLike)
        {
            _context.ReviewLikes.Add(reviewLike);
            await _context.SaveChangesAsync();
            return reviewLike;
        }

        public async Task<bool> DeleteAsync(Guid reviewLikeId)
        {
            var reviewLike = await GetByIdAsync(reviewLikeId);
            if (reviewLike == null) return false;

            _context.ReviewLikes.Remove(reviewLike);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteByReviewAndUserAsync(Guid reviewId, Guid userId)
        {
            var reviewLike = await GetByReviewAndUserAsync(reviewId, userId);
            if (reviewLike == null) return false;

            _context.ReviewLikes.Remove(reviewLike);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}