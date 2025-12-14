using Cintags.API.DTOs.Auth;
using Cintags.API.DTOs.Film;
using Cintags.API.DTOs.Review;
using Cintags.API.DTOs.Tag;

namespace Cintags.API.Services.Interfaces
{
    public interface ITagService
    {
        Task<TagDto?> GetTagByIdAsync(Guid tagId);
        Task<TagDto?> GetTagByNameAsync(string tagName);
        Task<List<TagDto>> GetAllTagsAsync();
        Task<List<TagDto>> GetPopularTagsAsync(int count = 20);
        Task<TagDto> CreateTagAsync(CreateTagDto createTagDto);
        Task<bool> DeleteTagAsync(Guid tagId);
        Task
        <List<TagStatisticsDto>> GetTagStatisticsAsync();
}
}