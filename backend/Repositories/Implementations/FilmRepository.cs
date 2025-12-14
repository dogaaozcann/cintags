using Microsoft.EntityFrameworkCore;
using Cintags.API.Data;
using Cintags.API.Models;
using Cintags.Api.Models;
using Cintags.API.Repositories.Interfaces;

namespace Cintags.API.Repositories.Implementations
{
    public class FilmRepository : IFilmRepository
    {
        private readonly AppDbContext _context;

        public FilmRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Film?> GetByIdAsync(Guid filmId)
        {
            return await _context.Films
                .Include(f => f.FilmTag)
                .ThenInclude(ft => ft.Tag)
                .FirstOrDefaultAsync(f => f.FilmId == filmId);
        }

        public async Task<Film?> GetByTitleAsync(string title)
        {
            return await _context.Films
                .Include(f => f.FilmTag)
                .ThenInclude(ft => ft.Tag)
                .FirstOrDefaultAsync(f => f.Title.ToLower() == title.ToLower());
        }

        public async Task<List<Film>> GetAllAsync(int pageNumber = 1, int pageSize = 20)
        {
            return await _context.Films
                .Include(f => f.FilmTag)
                .ThenInclude(ft => ft.Tag)
                .OrderByDescending(f => f.CreatedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<List<Film>> SearchByTitleAsync(string title, int pageNumber = 1, int pageSize = 20)
        {
            return await _context.Films
                .Include(f => f.FilmTag)
                .ThenInclude(ft => ft.Tag)
                .Where(f => f.Title.ToLower().Contains(title.ToLower()))
                .OrderBy(f => f.Title)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        // ✅ FIXED: Search by REVIEW tags (community tags) instead of FilmTag
        public async Task<List<Film>> GetByTagsAsync(List<string> tags, int pageNumber = 1, int pageSize = 20)
        {
            // Normalize tag names to lowercase for comparison
            var normalizedTags = tags.Select(t => t.ToLower()).ToList();
            
            // Get all film IDs that have at least one review with any of the tags
            var candidateFilmIds = await _context.Reviews
                .Where(r => _context.ReviewTags
                    .Any(rt => rt.ReviewId == r.ReviewId && 
                               _context.Tags.Any(t => rt.TagId == t.TagId && 
                                                      normalizedTags.Contains(t.TagName.ToLower()))))
                .Select(r => r.FilmId)
                .Distinct()
                .ToListAsync();

            // Now filter to only films that have ALL specified tags (AND logic)
            var filmIdsWithAllTags = new List<Guid>();
            
            foreach (var filmId in candidateFilmIds)
            {
                // Get all unique tag names for this film from its reviews
                var filmReviewTags = await _context.ReviewTags
                    .Where(rt => _context.Reviews.Any(r => r.ReviewId == rt.ReviewId && r.FilmId == filmId))
                    .Join(_context.Tags,
                        rt => rt.TagId,
                        t => t.TagId,
                        (rt, t) => t.TagName.ToLower())
                    .Distinct()
                    .ToListAsync();

                // Check if this film has ALL required tags
                bool hasAllTags = normalizedTags.All(tag => filmReviewTags.Contains(tag));
                
                if (hasAllTags)
                {
                    filmIdsWithAllTags.Add(filmId);
                }
            }

            // Return the films that match all tags
            var films = await _context.Films
                .Include(f => f.FilmTag)
                .ThenInclude(ft => ft.Tag)
                .Where(f => filmIdsWithAllTags.Contains(f.FilmId))
                .OrderByDescending(f => f.AverageRating)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return films;
        }

        public async Task<List<Film>> GetPopularAsync(int count = 10)
        {
            return await _context.Films
                .Include(f => f.FilmTag)
                .ThenInclude(ft => ft.Tag)
                .OrderByDescending(f => f.AverageRating)
                .Take(count)
                .ToListAsync();
        }

        public async Task<Film> CreateAsync(Film film)
        {
            film.CreatedAt = DateTime.UtcNow;
            _context.Films.Add(film);
            await _context.SaveChangesAsync();
            return film;
        }

        public async Task<Film> UpdateAsync(Film film)
        {
            _context.Films.Update(film);
            await _context.SaveChangesAsync();
            return film;
        }

        public async Task<bool> DeleteAsync(Guid filmId)
        {
            var film = await GetByIdAsync(filmId);
            if (film == null) return false;

            _context.Films.Remove(film);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<int> GetReviewCountAsync(Guid filmId)
        {
            return await _context.Reviews
                .CountAsync(r => r.FilmId == filmId);
        }

        public async Task<double> GetAverageRatingAsync(Guid filmId)
        {
            var reviews = await _context.Reviews
                .Where(r => r.FilmId == filmId)
                .ToListAsync();

            return reviews.Any() ? reviews.Average(r => r.Rating) : 0;
        }

        public async Task AddTagToFilmAsync(Guid filmId, Guid tagId)
        {
            var existingFilmTag = await _context.FilmTags
                .FirstOrDefaultAsync(ft => ft.FilmId == filmId && ft.TagId == tagId);

            if (existingFilmTag == null)
            {
                _context.FilmTags.Add(new FilmTag
                {
                    FilmTagId = Guid.NewGuid(),
                    FilmId = filmId,
                    TagId = tagId
                });
                await _context.SaveChangesAsync();
            }
        }

        public async Task RemoveTagFromFilmAsync(Guid filmId, Guid tagId)
        {
            var filmTag = await _context.FilmTags
                .FirstOrDefaultAsync(ft => ft.FilmId == filmId && ft.TagId == tagId);

            if (filmTag != null)
            {
                _context.FilmTags.Remove(filmTag);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<string>> GetFilmTagsAsync(Guid filmId)
        {
            return await _context.FilmTags
                .Where(ft => ft.FilmId == filmId)
                .Include(ft => ft.Tag)
                .Select(ft => ft.Tag!.TagName)
                .ToListAsync();
        }
    }
}