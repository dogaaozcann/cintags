using System;
using System.Collections.Generic;
using Cintags.Api.Models;

namespace Cintags.API.Models
{
    public class Film
    {

        public ICollection<FilmTag> FilmTag { get; set; } = new List<FilmTag>();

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
    }
}