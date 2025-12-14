namespace Cintags.API.DTOs.Review
{
    public class ReviewDto
    {
        public Guid ReviewId { get; set; }
        public Guid UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public Guid FilmId { get; set; }
        public string FilmTitle { get; set; } = string.Empty;
        public int Rating { get; set; }
        public string ReviewText { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public List<string> Tags { get; set; } = new();
        public int LikeCount { get; set; }
        public bool IsLikedByCurrentUser { get; set; }
    }
}