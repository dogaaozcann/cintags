using System.ComponentModel.DataAnnotations;

namespace Cintags.API.DTOs.Review
{
    public class UpdateReviewDto
    {
        [Range(0, 100, ErrorMessage = "Rating must be between 0 and 100")]
        public int? Rating { get; set; }

        [StringLength(5000, ErrorMessage = "Review text cannot exceed 5000 characters")]
        public string? ReviewText { get; set; }

        public List<string>? Tags { get; set; }
    }
}