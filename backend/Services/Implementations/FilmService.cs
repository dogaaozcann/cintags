using Cintags.API.DTOs.Film;
using Cintags.API.Models;
using Cintags.API.Repositories.Interfaces;
using Cintags.API.Services.Interfaces;

namespace Cintags.API.Services.Implementations
{
    public class FilmService : IFilmService
    {
        private readonly IFilmRepository _filmRepository;
        private readonly ITagRepository _tagRepository;
        private readonly IOmdbService _omdbService;

        public FilmService(
            IFilmRepository filmRepository,
            ITagRepository tagRepository,
            IOmdbService omdbService)
        {
            _filmRepository = filmRepository;
            _tagRepository = tagRepository;
            _omdbService = omdbService;
        }

        public async Task<FilmDto?> GetFilmByIdAsync(Guid filmId)
        {
            var film = await _filmRepository.GetByIdAsync(filmId);
            return film != null ? await MapToFilmDtoAsync(film) : null;
        }

        public async Task<List<FilmDto>> GetAllFilmsAsync(int pageNumber = 1, int pageSize = 20)
        {
            var films = await _filmRepository.GetAllAsync(pageNumber, pageSize);
            return await MapToFilmDtosAsync(films);
        }

        public async Task<List<FilmDto>> SearchFilmsByTitleAsync(string title, int pageNumber = 1, int pageSize = 20)
        {
            var films = await _filmRepository.SearchByTitleAsync(title, pageNumber, pageSize);
            return await MapToFilmDtosAsync(films);
        }

        public async Task<List<FilmDto>> GetFilmsByTagsAsync(List<string> tags, int pageNumber = 1, int pageSize = 20)
        {
            var films = await _filmRepository.GetByTagsAsync(tags, pageNumber, pageSize);
            return await MapToFilmDtosAsync(films);
        }

        public async Task<List<FilmDto>> GetPopularFilmsAsync(int count = 10)
        {
            var films = await _filmRepository.GetPopularAsync(count);
            return await MapToFilmDtosAsync(films);
        }

        public async Task<FilmDto> CreateFilmAsync(CreateFilmDto createFilmDto)
        {
            var existingFilm = await _filmRepository.GetByTitleAsync(createFilmDto.Title);
            if (existingFilm != null)
            {
                throw new InvalidOperationException("Film already exists");
            }

            var film = new Film
            {
                FilmId = Guid.NewGuid(),
                Title = createFilmDto.Title,
                Description = createFilmDto.Description,
                FilmYear = createFilmDto.FilmYear,
                Genre = createFilmDto.Genre,
                FilmType = createFilmDto.FilmType,
                Duration = createFilmDto.Duration,
                Episode = createFilmDto.Episode,
                PosterUrl = createFilmDto.PosterUrl,
                AverageRating = 0,
                CreatedAt = DateTime.UtcNow
            };

            var createdFilm = await _filmRepository.CreateAsync(film);
            return await MapToFilmDtoAsync(createdFilm);
        }

        public async Task<FilmDto?> UpdateFilmAsync(Guid filmId, UpdateFilmDto updateFilmDto)
        {
            var film = await _filmRepository.GetByIdAsync(filmId);
            if (film == null) return null;

            if (!string.IsNullOrEmpty(updateFilmDto.Title))
                film.Title = updateFilmDto.Title;
            if (!string.IsNullOrEmpty(updateFilmDto.Description))
                film.Description = updateFilmDto.Description;
            if (updateFilmDto.FilmYear.HasValue)
                film.FilmYear = updateFilmDto.FilmYear.Value;
            if (!string.IsNullOrEmpty(updateFilmDto.Genre))
                film.Genre = updateFilmDto.Genre;
            if (!string.IsNullOrEmpty(updateFilmDto.FilmType))
                film.FilmType = updateFilmDto.FilmType;
            if (updateFilmDto.Duration.HasValue)
                film.Duration = updateFilmDto.Duration.Value;
            if (updateFilmDto.Episode.HasValue)
                film.Episode = updateFilmDto.Episode.Value;
            if (!string.IsNullOrEmpty(updateFilmDto.PosterUrl))
                film.PosterUrl = updateFilmDto.PosterUrl;

            var updatedFilm = await _filmRepository.UpdateAsync(film);
            return await MapToFilmDtoAsync(updatedFilm);
        }

        
        public async Task<bool> DeleteFilmAsync(Guid filmId)
        {
            return await _filmRepository.DeleteAsync(filmId);
        }

        public async Task<FilmDto?> FetchAndSaveFromOmdbAsync(string title)
        {
            // First check if film already exists
            var existingFilm = await _filmRepository.GetByTitleAsync(title);
            if (existingFilm != null)
            {
                return await MapToFilmDtoAsync(existingFilm);
            }

            // Fetch from OMDb
            var omdbFilm = await _omdbService.SearchFilmAsync(title);
            if (omdbFilm == null)
            {
                throw new InvalidOperationException("Film not found in OMDb");
            }

            // Parse year - OMDb returns year as string like "2010" or "2010-2015"
            DateTime filmYear = DateTime.UtcNow;
            if (!string.IsNullOrEmpty(omdbFilm.Year))
            {
                // Extract first year from formats like "2010" or "2010-2015"
                var yearString = omdbFilm.Year.Split('-')[0].Trim();
                if (int.TryParse(yearString, out int year) && year >= 1800 && year <= 2100)
                {
                    filmYear = new DateTime(year, 1, 1, 0, 0, 0, DateTimeKind.Utc);
                }
            }

            // Parse runtime
            int duration = ParseRuntime(omdbFilm.Runtime);

            // Create film entity with safe defaults for missing data
            var film = new Film
            {
                FilmId = Guid.NewGuid(),
                Title = omdbFilm.Title ?? "Unknown Title",
                Description = omdbFilm.Plot ?? "No description available",
                FilmYear = filmYear,
                Genre = omdbFilm.Genre ?? "Unknown",
                FilmType = omdbFilm.Type ?? "movie",
                Duration = duration,
                Episode = 0,
                PosterUrl = (omdbFilm.Poster != null && omdbFilm.Poster != "N/A") 
                    ? omdbFilm.Poster 
                    : "https://via.placeholder.com/300x450?text=No+Poster",
                AverageRating = 0,
                CreatedAt = DateTime.UtcNow
            };

            try
            {
                var createdFilm = await _filmRepository.CreateAsync(film);
                return await MapToFilmDtoAsync(createdFilm);
            }
            catch (Exception ex)
            {
                // Log and rethrow with more context
                Console.WriteLine($"Error creating film: {ex.Message}");
                Console.WriteLine($"Film data - Title: {film.Title}, Year: {film.FilmYear}, Genre: {film.Genre}");
                throw new InvalidOperationException($"Failed to save film to database: {ex.Message}", ex);
            }
        }

        public async Task AddTagToFilmAsync(Guid filmId, string tagName)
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

            await _filmRepository.AddTagToFilmAsync(filmId, tag.TagId);
        }

        public async Task RemoveTagFromFilmAsync(Guid filmId, string tagName)
        {
            var tag = await _tagRepository.GetByNameAsync(tagName);
            if (tag != null)
            {
                await _filmRepository.RemoveTagFromFilmAsync(filmId, tag.TagId);
            }
        }

        private async Task<FilmDto> MapToFilmDtoAsync(Film film)
        {
            var tags = await _filmRepository.GetFilmTagsAsync(film.FilmId);
            var reviewCount = await _filmRepository.GetReviewCountAsync(film.FilmId);
            
            // NEW: Get community tags from reviews with usage count
            var communityTags = await _tagRepository.GetFilmTagStatisticsAsync(film.FilmId);
            var sortedTags = communityTags
                .OrderByDescending(kvp => kvp.Value)
                .Select(kvp => kvp.Key)
                .ToList();

            return new FilmDto
            {
                FilmId = film.FilmId,
                Title = film.Title,
                Description = film.Description,
                FilmYear = film.FilmYear,
                Genre = film.Genre,
                FilmType = film.FilmType,
                Duration = film.Duration,
                Episode = film.Episode,
                PosterUrl = film.PosterUrl,
                AverageRating = film.AverageRating,
                CreatedAt = film.CreatedAt,
                Tags = sortedTags.Any() ? sortedTags : tags, // Use review tags if available, otherwise film tags
                ReviewCount = reviewCount
            };
        }

        private async Task<List<FilmDto>> MapToFilmDtosAsync(List<Film> films)
        {
            var filmDtos = new List<FilmDto>();
            foreach (var film in films)
            {
                filmDtos.Add(await MapToFilmDtoAsync(film));
            }
            return filmDtos;
        }

        private int ParseRuntime(string runtime)
        {
            if (string.IsNullOrEmpty(runtime)) return 0;
            
            // Runtime comes as "116 min" from OMDb
            var match = System.Text.RegularExpressions.Regex.Match(runtime, @"\d+");
            return match.Success ? int.Parse(match.Value) : 0;
        }
    }
}