using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using Cintags.API.Models;

namespace Cintags.Api.Models
{
    public class FilmTag
{
    public Guid FilmTagId { get; set; }

    public Guid FilmId { get; set; }
    public Film? Film { get; set; }

    public Guid TagId { get; set; }
        public Tag? Tag { get; set; }
    }
    }


