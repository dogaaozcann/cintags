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
            var tagUsageCounts = await _context.FilmTags
                .GroupBy(ft => ft.TagId)
                .Select(g => new { TagId = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .Take(count)
                .ToListAsync();

            var tagIds = tagUsageCounts.Select(x => x.TagId).ToList();
            var tags = await _context.Tags
                .Where(t => tagIds.Contains(t.TagId))
                .ToListAsync();

            return tags
                .OrderByDescending(t => tagUsageCounts.First(x => x.TagId == t.TagId).Count)
                .ToList();
        }

        public async Task<Tag> CreateAsync(Tag tag)
        {
            tag.CreatedAt = DateTime.UtcNow;
            _context.Tags.Add(tag);
            await _context.SaveChangesAsync();
            return tag;
        }

        public async Task<Tag> UpdateAsync(Tag tag)
        {
            _context.Tags.Update(tag);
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
            return await _context.FilmTags
                .CountAsync(ft => ft.TagId == tagId);
        }

        public async Task<Dictionary<Guid, int>> GetTagStatisticsAsync()
        {
            return await _context.FilmTags
                .GroupBy(ft => ft.TagId)
                .Select(g => new { TagId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.TagId, x => x.Count);
        }
    }
}