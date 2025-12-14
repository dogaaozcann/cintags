using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Cintags.API.DTOs.Film;
using Cintags.API.Services.Interfaces;
using Cintags.API.Repositories.Interfaces;
using System.Linq;

namespace Cintags.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FilmController : ControllerBase
    {
        private readonly IFilmService _filmService;
        private readonly ITagRepository _tagRepository;

        public FilmController(IFilmService filmService, ITagRepository tagRepository)
        {
            _filmService = filmService;
            _tagRepository = tagRepository;
        }

        /// <summary>
        /// Get film by ID
        /// </summary>
        [HttpGet("{filmId}")]
        [ProducesResponseType(typeof(FilmDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetFilmById(Guid filmId)
        {
            try
            {
                var film = await _filmService.GetFilmByIdAsync(filmId);
                if (film == null)
                {
                    return NotFound(new { message = "Film not found" });
                }
                return Ok(film);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }

        /// <summary>
        /// Get all films with pagination
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(List<FilmDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllFilms([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20)
        {
            try
            {
                var films = await _filmService.GetAllFilmsAsync(pageNumber, pageSize);
                return Ok(films);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }

        /// <summary>
        /// Search films by title
        /// </summary>
        [HttpGet("search")]
        [ProducesResponseType(typeof(List<FilmDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> SearchFilms([FromQuery] string title, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20)
        {
            try
            {
                var films = await _filmService.SearchFilmsByTitleAsync(title, pageNumber, pageSize);
                return Ok(films);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }

        /// <summary>
        /// Get films by tags (AND logic)
        /// </summary>
        [HttpPost("search-by-tags")]
        [ProducesResponseType(typeof(List<FilmDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetFilmsByTags([FromBody] List<string> tags, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20)
        {
            try
            {
                // Log for debugging
                Console.WriteLine($"Received tags: {string.Join(", ", tags ?? new List<string>())}");
                
                // Handle null or empty tags
                if (tags == null || tags.Count == 0)
                {
                    return Ok(new List<FilmDto>());
                }
                
                var films = await _filmService.GetFilmsByTagsAsync(tags, pageNumber, pageSize);
                
                Console.WriteLine($"Found {films.Count} films matching tags");
                
                return Ok(films);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetFilmsByTags: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }

        /// <summary>
        /// Get popular films
        /// </summary>
        [HttpGet("popular")]
        [ProducesResponseType(typeof(List<FilmDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetPopularFilms([FromQuery] int count = 10)
        {
            try
            {
                var films = await _filmService.GetPopularFilmsAsync(count);
                return Ok(films);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }

        /// <summary>
        /// Create a new film manually
        /// </summary>
        [HttpPost]
        [Authorize]
        [ProducesResponseType(typeof(FilmDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateFilm([FromBody] CreateFilmDto createFilmDto)
        {
            try
            {
                var film = await _filmService.CreateFilmAsync(createFilmDto);
                return CreatedAtAction(nameof(GetFilmById), new { filmId = film.FilmId }, film);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }

        /// <summary>
        /// Fetch film from OMDb and save
        /// </summary>
        [HttpPost("fetch-omdb")]
        [ProducesResponseType(typeof(FilmDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> FetchFromOmdb([FromBody] FetchOmdbRequestDto request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request?.Title))
                {
                    return BadRequest(new { message = "Title is required" });
                }

                // First check if film already exists in database
                var existingFilms = await _filmService.SearchFilmsByTitleAsync(request.Title, 1, 10);
                var exactMatch = existingFilms?.FirstOrDefault(f => 
                    f.Title.Equals(request.Title, StringComparison.OrdinalIgnoreCase));
                
                if (exactMatch != null)
                {
                    return Ok(exactMatch);
                }

                var film = await _filmService.FetchAndSaveFromOmdbAsync(request.Title);
                return Ok(film);
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Microsoft.EntityFrameworkCore.DbUpdateException dbEx)
            {
                // If it's a duplicate key error, try to find and return the existing film
                if (dbEx.InnerException?.Message?.Contains("duplicate") == true || 
                    dbEx.InnerException?.Message?.Contains("UNIQUE") == true)
                {
                    var existingFilms = await _filmService.SearchFilmsByTitleAsync(request.Title, 1, 10);
                    var exactMatch = existingFilms?.FirstOrDefault(f => 
                        f.Title.Equals(request.Title, StringComparison.OrdinalIgnoreCase));
                    
                    if (exactMatch != null)
                    {
                        return Ok(exactMatch);
                    }
                }
                
                return StatusCode(500, new { 
                    message = "Database error while saving film", 
                    error = dbEx.Message, 
                    details = dbEx.InnerException?.Message 
                });
            }
            catch (Exception ex)
            {
                // Log the full error for debugging
                Console.WriteLine($"Error in FetchFromOmdb: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                if (ex.InnerException != null)
                {
                    Console.WriteLine($"Inner exception: {ex.InnerException.Message}");
                }
                
                return StatusCode(500, new { 
                    message = "An error occurred while fetching from OMDb", 
                    error = ex.Message, 
                    details = ex.InnerException?.Message 
                });
            }
        }

        /// <summary>
        /// Update film
        /// </summary>
        [HttpPut("{filmId}")]
        [Authorize]
        [ProducesResponseType(typeof(FilmDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateFilm(Guid filmId, [FromBody] UpdateFilmDto updateFilmDto)
        {
            try
            {
                var film = await _filmService.UpdateFilmAsync(filmId, updateFilmDto);
                if (film == null)
                {
                    return NotFound(new { message = "Film not found" });
                }
                return Ok(film);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }

        /// <summary>
        /// Delete film
        /// </summary>
        [HttpDelete("{filmId}")]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteFilm(Guid filmId)
        {
            try
            {
                var deleted = await _filmService.DeleteFilmAsync(filmId);
                if (!deleted)
                {
                    return NotFound(new { message = "Film not found" });
                }
                return Ok(new { message = "Film deleted successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }

        /// <summary>
        /// Add tag to film
        /// </summary>
        [HttpPost("{filmId}/tags")]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> AddTagToFilm(Guid filmId, [FromBody] string tagName)
        {
            try
            {
                await _filmService.AddTagToFilmAsync(filmId, tagName);
                return Ok(new { message = "Tag added successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }

        /// <summary>
        /// Remove tag from film
        /// </summary>
        [HttpDelete("{filmId}/tags/{tagName}")]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> RemoveTagFromFilm(Guid filmId, string tagName)
        {
            try
            {
                await _filmService.RemoveTagFromFilmAsync(filmId, tagName);
                return Ok(new { message = "Tag removed successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }

        /// <summary>
        /// Get community tag statistics for a film (from reviews)
        /// </summary>
        [HttpGet("{filmId}/community-tags")]
        [ProducesResponseType(typeof(List<FilmTagStatDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetFilmCommunityTags(Guid filmId)
        {
            try
            {
                var tagStats = await _tagRepository.GetFilmTagStatisticsAsync(filmId);
                var result = tagStats
                    .OrderByDescending(kvp => kvp.Value)
                    .Select(kvp => new FilmTagStatDto
                    {
                        TagName = kvp.Key,
                        UsageCount = kvp.Value
                    })
                    .ToList();
                
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }
    }

    // Helper DTO for fetch-omdb endpoint
    public class FetchOmdbRequestDto
    {
        public string Title { get; set; } = string.Empty;
    }
}