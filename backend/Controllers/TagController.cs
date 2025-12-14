using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Cintags.API.DTOs.Tag;
using Cintags.API.Services.Interfaces;

namespace Cintags.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TagController : ControllerBase
    {
        private readonly ITagService _tagService;

        public TagController(ITagService tagService)
        {
            _tagService = tagService;
        }

        /// <summary>
        /// Get tag by ID
        /// </summary>
        [HttpGet("{tagId}")]
        [ProducesResponseType(typeof(TagDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetTagById(Guid tagId)
        {
            try
            {
                var tag = await _tagService.GetTagByIdAsync(tagId);
                if (tag == null)
                {
                    return NotFound(new { message = "Tag not found" });
                }

                return Ok(tag);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }

        /// <summary>
        /// Get tag by name
        /// </summary>
        [HttpGet("name/{tagName}")]
        [ProducesResponseType(typeof(TagDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetTagByName(string tagName)
        {
            try
            {
                var tag = await _tagService.GetTagByNameAsync(tagName);
                if (tag == null)
                {
                    return NotFound(new { message = "Tag not found" });
                }

                return Ok(tag);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }

        /// <summary>
        /// Get all tags
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(List<TagDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllTags()
        {
            try
            {
                var tags = await _tagService.GetAllTagsAsync();
                return Ok(tags);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }

        /// <summary>
        /// Get popular tags
        /// </summary>
        [HttpGet("popular")]
        [ProducesResponseType(typeof(List<TagDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetPopularTags([FromQuery] int count = 20)
        {
            try
            {
                var tags = await _tagService.GetPopularTagsAsync(count);
                return Ok(tags);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }

        /// <summary>
        /// Get tag statistics
        /// </summary>
        [HttpGet("statistics")]
        [ProducesResponseType(typeof(List<TagStatisticsDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetTagStatistics()
        {
            try
            {
                var statistics = await _tagService.GetTagStatisticsAsync();
                return Ok(statistics);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }

        /// <summary>
        /// Create a new tag (requires authentication)
        /// </summary>
        [HttpPost]
        [Authorize]
        [ProducesResponseType(typeof(TagDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> CreateTag([FromBody] CreateTagDto createTagDto)
        {
            try
            {
                var tag = await _tagService.CreateTagAsync(createTagDto);
                return CreatedAtAction(nameof(GetTagById), new { tagId = tag.TagId }, tag);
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
        /// Delete a tag (requires authentication)
        /// </summary>
        [HttpDelete("{tagId}")]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> DeleteTag(Guid tagId)
        {
            try
            {
                var deleted = await _tagService.DeleteTagAsync(tagId);
                if (!deleted)
                {
                    return NotFound(new { message = "Tag not found" });
                }

                return Ok(new { message = "Tag deleted successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }
    }
}