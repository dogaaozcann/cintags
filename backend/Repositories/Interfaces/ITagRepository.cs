using Cintags.API.Models;

namespace Cintags.API.Repositories.Interfaces
{
    public interface ITagRepository
    {
        // Existing methods (keep all)
        Task<Tag?> GetByIdAsync(Guid tagId);
        Task<Tag?> GetByNameAsync(string tagName);
        Task<List<Tag>> GetAllAsync();
        Task<List<Tag>> GetPopularTagsAsync(int count = 20);
        Task<Tag> CreateAsync(Tag tag);
        Task<bool> DeleteAsync(Guid tagId);
        Task<int> GetUsageCountAsync(Guid tagId);
        Task<Dictionary<Guid, int>> GetTagStatisticsAsync();
        
        // NEW: Get film-specific tag statistics from reviews
        Task<Dictionary<string, int>> GetFilmTagStatisticsAsync(Guid filmId);
        
        // NEW: Get global tag statistics from reviews
        Task<Dictionary<Guid, int>> GetReviewTagStatisticsAsync();
    }
}