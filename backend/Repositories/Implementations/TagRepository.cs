using Microsoft.EntityFrameworkCore;
using Cintags.API.Data;
using Cintags.API.Models;
using Cintags.API.Repositories.Interfaces;

namespace Cintags.API.Repositories.Implementations
{
    public class TagRepository : ITagRepository
    {
        private readonly AppDbContext _context;

        public TagRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Tag?> GetByIdAsync(Guid tagId)
        {
            return await _context.Tags.FindAsync(tagId);
        }

        public async Task<Tag?> GetByNameAsync(string tagName)
        {
            return await _context.Tags
                .FirstOrDefaultAsync(t => t.TagName.ToLower() == tagName.ToLower());
        }

        public async Task<List<Tag>> GetAllAsync()
        {
            return await _context.Tags
                .OrderBy(t => t.TagName)
                .ToListAsync();
        }

        public async Task<List<Tag>> GetPopularTagsAsync(int count = 20)
        {
            var filmTagCounts = await _context.FilmTags
                .GroupBy(ft => ft.TagId)
                .Select(g => new { TagId = g.Key, Count = g.Count() })
                .ToListAsync();

            var reviewTagCounts = await _context.ReviewTags
                .GroupBy(rt => rt.TagId)
                .Select(g => new { TagId = g.Key, Count = g.Count() })
                .ToListAsync();

            // Combine both counts
            var combinedCounts = filmTagCounts
                .Concat(reviewTagCounts)
                .GroupBy(x => x.TagId)
                .Select(g => new { TagId = g.Key, TotalCount = g.Sum(x => x.Count) })
                .OrderByDescending(x => x.TotalCount)
                .Take(count)
                .Select(x => x.TagId)
                .ToList();

            return await _context.Tags
                .Where(t => combinedCounts.Contains(t.TagId))
                .ToListAsync();
        }

        public async Task<Tag> CreateAsync(Tag tag)
        {
            _context.Tags.Add(tag);
            await _context.SaveChangesAsync();
            return tag;
        }

        public async Task<bool> DeleteAsync(Guid tagId)
        {
            var tag = await GetByIdAsync(tagId);
            if (tag == null) return false;

            _context.Tags.Remove(tag);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<int> GetUsageCountAsync(Guid tagId)
        {
            var filmCount = await _context.FilmTags.CountAsync(ft => ft.TagId == tagId);
            var reviewCount = await _context.ReviewTags.CountAsync(rt => rt.TagId == tagId);
            return filmCount + reviewCount;
        }

        public async Task<Dictionary<Guid, int>> GetTagStatisticsAsync()
        {
            var filmStats = await _context.FilmTags
                .GroupBy(ft => ft.TagId)
                .Select(g => new { TagId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.TagId, x => x.Count);

            var reviewStats = await _context.ReviewTags
                .GroupBy(rt => rt.TagId)
                .Select(g => new { TagId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.TagId, x => x.Count);

            // Merge both dictionaries
            var result = new Dictionary<Guid, int>();
            foreach (var kvp in filmStats)
            {
                result[kvp.Key] = kvp.Value;
            }
            foreach (var kvp in reviewStats)
            {
                if (result.ContainsKey(kvp.Key))
                    result[kvp.Key] += kvp.Value;
                else
                    result[kvp.Key] = kvp.Value;
            }
            return result;
        }

        // NEW: Get film-specific tag statistics from reviews
        public async Task<Dictionary<string, int>> GetFilmTagStatisticsAsync(Guid filmId)
        {
            return await _context.ReviewTags
                .Where(rt => _context.Reviews.Any(r => r.ReviewId == rt.ReviewId && r.FilmId == filmId))
                .Join(_context.Tags,
                    rt => rt.TagId,
                    t => t.TagId,
                    (rt, t) => t.TagName)
                .GroupBy(tagName => tagName)
                .Select(g => new { TagName = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.TagName, x => x.Count);
        }

        // NEW: Get global review tag statistics
        public async Task<Dictionary<Guid, int>> GetReviewTagStatisticsAsync()
        {
            return await _context.ReviewTags
                .GroupBy(rt => rt.TagId)
                .Select(g => new { TagId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.TagId, x => x.Count);
        }
    }
}