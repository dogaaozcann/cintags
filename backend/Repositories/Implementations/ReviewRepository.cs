using Microsoft.EntityFrameworkCore;
using Cintags.API.Data;
using Cintags.API.Models;
using Cintags.API.Repositories.Interfaces;

namespace Cintags.API.Repositories.Implementations
{
    public class ReviewRepository : IReviewRepository
    {
        private readonly AppDbContext _context;

        public ReviewRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Review?> GetByIdAsync(Guid reviewId)
        {
            return await _context.Reviews.FindAsync(reviewId);
        }

        public async Task<List<Review>> GetByFilmIdAsync(Guid filmId)
        {
            return await _context.Reviews
                .Where(r => r.FilmId == filmId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task<List<Review>> GetByUserIdAsync(Guid userId)
        {
            return await _context.Reviews
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task<List<Review>> GetAllAsync(int pageNumber = 1, int pageSize = 20)
        {
            return await _context.Reviews
                .OrderByDescending(r => r.CreatedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<Review> CreateAsync(Review review)
        {
            _context.Reviews.Add(review);
            await _context.SaveChangesAsync();
            return review;
        }

        public async Task<Review> UpdateAsync(Review review)
        {
            _context.Reviews.Update(review);
            await _context.SaveChangesAsync();
            return review;
        }

        public async Task<bool> DeleteAsync(Guid reviewId)
        {
            var review = await GetByIdAsync(reviewId);
            if (review == null) return false;

            _context.Reviews.Remove(review);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<Review?> GetByUserAndFilmAsync(Guid userId, Guid filmId)
        {
            return await _context.Reviews
                .FirstOrDefaultAsync(r => r.UserId == userId && r.FilmId == filmId);
        }

        public async Task<int> GetLikeCountAsync(Guid reviewId)
        {
            return await _context.ReviewLikes
                .CountAsync(rl => rl.ReviewId == reviewId);
        }

        public async Task<bool> IsLikedByUserAsync(Guid reviewId, Guid userId)
        {
            return await _context.ReviewLikes
                .AnyAsync(rl => rl.ReviewId == reviewId && rl.UserId == userId);
        }

        // NEW: Get review tags
        public async Task<List<string>> GetReviewTagsAsync(Guid reviewId)
        {
            return await _context.ReviewTags
                .Where(rt => rt.ReviewId == reviewId)
                .Join(_context.Tags,
                    rt => rt.TagId,
                    t => t.TagId,
                    (rt, t) => t.TagName)
                .ToListAsync();
        }

        // NEW: Add tag to review
        public async Task AddTagToReviewAsync(Guid reviewId, Guid tagId)
        {
            var exists = await _context.ReviewTags
                .AnyAsync(rt => rt.ReviewId == reviewId && rt.TagId == tagId);
            
            if (!exists)
            {
                _context.ReviewTags.Add(new ReviewTag
                {
                    ReviewTagId = Guid.NewGuid(),
                    ReviewId = reviewId,
                    TagId = tagId
                });
                await _context.SaveChangesAsync();
            }
        }

        // NEW: Remove tag from review
        public async Task RemoveTagFromReviewAsync(Guid reviewId, Guid tagId)
        {
            var reviewTag = await _context.ReviewTags
                .FirstOrDefaultAsync(rt => rt.ReviewId == reviewId && rt.TagId == tagId);
            
            if (reviewTag != null)
            {
                _context.ReviewTags.Remove(reviewTag);
                await _context.SaveChangesAsync();
            }
        }

        // NEW: Get top reviews by likes
        public async Task<List<Review>> GetTopReviewsByLikesAsync(int count = 4)
        {
            return await _context.Reviews
                .Select(r => new
                {
                    Review = r,
                    LikeCount = _context.ReviewLikes.Count(rl => rl.ReviewId == r.ReviewId)
                })
                .OrderByDescending(x => x.LikeCount)
                .ThenByDescending(x => x.Review.CreatedAt)
                .Take(count)
                .Select(x => x.Review)
                .ToListAsync();
        }

        // NEW: Get liked reviews by user
        public async Task<List<Review>> GetLikedReviewsByUserAsync(Guid userId)
        {
            return await _context.ReviewLikes
                .Where(rl => rl.UserId == userId)
                .Join(_context.Reviews,
                    rl => rl.ReviewId,
                    r => r.ReviewId,
                    (rl, r) => r)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }
    }
}