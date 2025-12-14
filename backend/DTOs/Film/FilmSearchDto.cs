using System.ComponentModel.DataAnnotations;

namespace Cintags.API.DTOs.Film
{

    // DTO for film search criteria
    public class FilmSearchDto
    {
        public string? Title { get; set; }
        public string? Genre { get; set; }
        public List<string>? Tags { get; set; }
        public int? MinRating { get; set; }
        public int? MaxRating { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }

}