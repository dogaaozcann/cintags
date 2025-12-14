using System.ComponentModel.DataAnnotations;

namespace Cintags.API.DTOs.Tag
{
    public class TagDto
    {
        public Guid TagId { get; set; }
        public string TagName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public int UsageCount { get; set; }
    }   
}
