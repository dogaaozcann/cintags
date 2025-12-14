using Cintags.API.Models;
using Cintags.Api.Models;

namespace Cintags.API.Repositories.Interfaces
{
    public interface IFilmRepository
    {
        Task<Film?> GetByIdAsync(Guid filmId);
        Task<Film?> GetByTitleAsync(string title);
        Task<List<Film>> GetAllAsync(int pageNumber = 1, int pageSize = 20);
        Task<List<Film>> SearchByTitleAsync(string title, int pageNumber = 1, int pageSize = 20);
        Task<List<Film>> GetByTagsAsync(List<string> tags, int pageNumber = 1, int pageSize = 20);
        Task<List<Film>> GetPopularAsync(int count = 10);
        Task<Film> CreateAsync(Film film);
        Task<Film> UpdateAsync(Film film);
        Task<bool> DeleteAsync(Guid filmId);
        Task<int> GetReviewCountAsync(Guid filmId);
        Task<double> GetAverageRatingAsync(Guid filmId);
        Task AddTagToFilmAsync(Guid filmId, Guid tagId);
        Task RemoveTagFromFilmAsync(Guid filmId, Guid tagId);
        Task<List<string>> GetFilmTagsAsync(Guid filmId);
    }
}