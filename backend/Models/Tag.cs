using System;
using System.Collections.Generic;
using Cintags.Api.Models;

namespace Cintags.API.Models
{
    public class Tag
    {
        public ICollection<FilmTag> FilmTags { get; set; } = new List<FilmTag>();
        public Guid TagId { get; set; }
        public string TagName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}