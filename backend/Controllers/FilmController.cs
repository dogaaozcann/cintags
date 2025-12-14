using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Cintags.API.DTOs.Film;
using Cintags.API.Services.Interfaces;

namespace Cintags.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FilmController : ControllerBase
    {
        private readonly IFilmService _filmService;

        public FilmController(IFilmService filmService)
        {
            _filmService = filmService;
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
                var films = await _filmService.GetFilmsByTagsAsync(tags, pageNumber, pageSize);
                return Ok(films);
            }
            catch (Exception ex)
            {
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
        [Authorize]
        [ProducesResponseType(typeof(FilmDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> FetchFromOmdb([FromBody] string title)
        {
            try
            {
                var film = await _filmService.FetchAndSaveFromOmdbAsync(title);
                return Ok(film);
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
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
    }
}