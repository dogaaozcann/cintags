using System.ComponentModel.DataAnnotations;

namespace Cintags.API.DTOs.Tag
{
        public class CreateTagDto
    {
        [Required]
        [StringLength(50, MinimumLength = 2)]
        public string TagName { get; set; } = string.Empty;
    }
}