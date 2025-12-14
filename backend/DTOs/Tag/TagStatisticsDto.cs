using System.ComponentModel.DataAnnotations;

namespace Cintags.API.DTOs.Tag
{
    public class TagStatisticsDto
    {
        public Guid TagId { get; set; }
        public string TagName { get; set; } = string.Empty;
        public int FilmCount { get; set; }
        public int ReviewCount { get; set; }
        public double Popularity { get; set; }
    }
}