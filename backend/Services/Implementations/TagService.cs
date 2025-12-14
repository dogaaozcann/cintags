using Cintags.API.DTOs.Tag;
using Cintags.API.Models;
using Cintags.API.Repositories.Interfaces;
using Cintags.API.Services.Interfaces;

namespace Cintags.API.Services.Implementations
{
    public class TagService : ITagService
    {
        private readonly ITagRepository _tagRepository;

        public TagService(ITagRepository tagRepository)
        {
            _tagRepository = tagRepository;
        }

        public async Task<TagDto?> GetTagByIdAsync(Guid tagId)
        {
            var tag = await _tagRepository.GetByIdAsync(tagId);
            if (tag == null) return null;

            return await MapToTagDtoAsync(tag);
        }

        public async Task<TagDto?> GetTagByNameAsync(string tagName)
        {
            var tag = await _tagRepository.GetByNameAsync(tagName);
            if (tag == null) return null;

            return await MapToTagDtoAsync(tag);
        }

        public async Task<List<TagDto>> GetAllTagsAsync()
        {
            var tags = await _tagRepository.GetAllAsync();
            var tagDtos = new List<TagDto>();

            foreach (var tag in tags)
            {
                tagDtos.Add(await MapToTagDtoAsync(tag));
            }

            return tagDtos;
        }

        public async Task<List<TagDto>> GetPopularTagsAsync(int count = 20)
        {
            var tags = await _tagRepository.GetPopularTagsAsync(count);
            var tagDtos = new List<TagDto>();

            foreach (var tag in tags)
            {
                tagDtos.Add(await MapToTagDtoAsync(tag));
            }

            return tagDtos;
        }

        public async Task<TagDto> CreateTagAsync(CreateTagDto createTagDto)
        {
            // Check if tag already exists
            var existingTag = await _tagRepository.GetByNameAsync(createTagDto.TagName);
            if (existingTag != null)
            {
                throw new InvalidOperationException("Tag already exists");
            }

            var tag = new Tag
            {
                TagId = Guid.NewGuid(),
                TagName = createTagDto.TagName,
                CreatedAt = DateTime.UtcNow
            };

            var createdTag = await _tagRepository.CreateAsync(tag);
            return await MapToTagDtoAsync(createdTag);
        }

        public async Task<bool> DeleteTagAsync(Guid tagId)
        {
            return await _tagRepository.DeleteAsync(tagId);
        }

        public async Task<List<TagStatisticsDto>> GetTagStatisticsAsync()
        {
            var allTags = await _tagRepository.GetAllAsync();
            var statistics = await _tagRepository.GetTagStatisticsAsync();

            var statsDtos = new List<TagStatisticsDto>();

            foreach (var tag in allTags)
            {
                var usageCount = statistics.ContainsKey(tag.TagId) ? statistics[tag.TagId] : 0;

                statsDtos.Add(new TagStatisticsDto
                {
                    TagId = tag.TagId,
                    TagName = tag.TagName,
                    FilmCount = usageCount,
                    ReviewCount = 0, // Can be extended to track review-specific tags
                    Popularity = usageCount
                });
            }

            return statsDtos.OrderByDescending(s => s.Popularity).ToList();
        }

        private async Task<TagDto> MapToTagDtoAsync(Tag tag)
        {
            var usageCount = await _tagRepository.GetUsageCountAsync(tag.TagId);

            return new TagDto
            {
                TagId = tag.TagId,
                TagName = tag.TagName,
                CreatedAt = tag.CreatedAt,
                UsageCount = usageCount
            };
        }
    }
}