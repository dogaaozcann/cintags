using System.ComponentModel.DataAnnotations;

namespace Cintags.API.DTOs.Film
{

    // DTO for updating a film
    public class UpdateFilmDto
    {
        [StringLength(200, MinimumLength = 1)]
        public string? Title { get; set; }

        [StringLength(2000)]
        public string? Description { get; set; }

        public DateTime? FilmYear { get; set; }

        [StringLength(100)]
        public string? Genre { get; set; }

        [StringLength(50)]
        public string? FilmType { get; set; }

        [Range(1, 1000)]
        public int? Duration { get; set; }

        public int? Episode { get; set; }

        [Url]
        [StringLength(500)]
        public string? PosterUrl { get; set; }
    }  
}         