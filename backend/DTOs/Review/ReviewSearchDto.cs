namespace Cintags.API.DTOs.Review
{
    public class ReviewSearchDto
    {
        public Guid? FilmId { get; set; }
        public Guid? UserId { get; set; }
        public int? MinRating { get; set; }
        public int? MaxRating { get; set; }
        public List<string>? Tags { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }
}