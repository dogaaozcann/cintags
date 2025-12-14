using Cintags.API.DTOs.Auth;
using Cintags.API.DTOs.Film;
using Cintags.API.DTOs.Review;
using Cintags.API.DTOs.Tag;

namespace Cintags.API.Services.Interfaces
{
    public interface IFilmService
    {
        Task<FilmDto?> GetFilmByIdAsync(Guid filmId);
        Task<List<FilmDto>> GetAllFilmsAsync(int pageNumber = 1, int pageSize = 20);
        Task<List<FilmDto>> SearchFilmsByTitleAsync(string title, int pageNumber = 1, int pageSize = 20);
        Task<List<FilmDto>> GetFilmsByTagsAsync(List<string> tags, int pageNumber = 1, int pageSize = 20);
        Task<List<FilmDto>> GetPopularFilmsAsync(int count = 10);
        Task<FilmDto> CreateFilmAsync(CreateFilmDto createFilmDto);
        Task<FilmDto?> UpdateFilmAsync(Guid filmId, UpdateFilmDto updateFilmDto);
        Task<bool> DeleteFilmAsync(Guid filmId);
        Task<FilmDto?> FetchAndSaveFromOmdbAsync(string title);
        Task AddTagToFilmAsync(Guid filmId, string tagName);
        Task RemoveTagFromFilmAsync(Guid filmId, string tagName);
    }
}