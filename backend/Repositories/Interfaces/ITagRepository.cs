using Cintags.API.Models;
using Cintags.Api.Models;

namespace Cintags.API.Repositories.Interfaces
{
public interface ITagRepository
    {
        Task<Tag?> GetByIdAsync(Guid tagId);
        Task<Tag?> GetByNameAsync(string tagName);
        Task<List<Tag>> GetAllAsync();
        Task<List<Tag>> GetPopularTagsAsync(int count = 20);
        Task<Tag> CreateAsync(Tag tag);
        Task<Tag> UpdateAsync(Tag tag);
        Task<bool> DeleteAsync(Guid tagId);
        Task<int> GetUsageCountAsync(Guid tagId);
        Task<Dictionary<Guid, int>> GetTagStatisticsAsync();
    }  

 }