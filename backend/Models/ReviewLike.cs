using System;
using System.Collections.Generic;

namespace Cintags.API.Models
{
    public class ReviewLike
    {
        public Guid ReviewLikeId { get; set; }
        public Guid ReviewId { get; set; }
        public Guid UserId { get; set; }
    }
}