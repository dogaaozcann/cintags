using System.ComponentModel.DataAnnotations;

namespace Cintags.API.DTOs.Film
{
    // DTO for creating a new film
    public class CreateFilmDto
    {
        [Required]
        [StringLength(200, MinimumLength = 1)]
        public string Title { get; set; } = string.Empty;

        [StringLength(2000)]
        public string Description { get; set; } = string.Empty;

        [Required]
        public DateTime FilmYear { get; set; }

        [StringLength(100)]
        public string Genre { get; set; } = string.Empty;

        [StringLength(50)]
        public string FilmType { get; set; } = string.Empty;

        [Range(1, 1000)]
        public int Duration { get; set; }

        public int Episode { get; set; }

        [Url]
        [StringLength(500)]
        public string PosterUrl { get; set; } = string.Empty;
    }


}