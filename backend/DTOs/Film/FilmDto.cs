using System.ComponentModel.DataAnnotations;

namespace Cintags.API.DTOs.Film
{
    // Main Film DTO for responses
    public class FilmDto
    {
        public Guid FilmId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime FilmYear { get; set; }
        public string Genre { get; set; } = string.Empty;
        public string FilmType { get; set; } = string.Empty;
        public int Duration { get; set; }
        public int Episode { get; set; }
        public string PosterUrl { get; set; } = string.Empty;
        public int AverageRating { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<string> Tags { get; set; } = new();
        public int ReviewCount { get; set; }
    }

}