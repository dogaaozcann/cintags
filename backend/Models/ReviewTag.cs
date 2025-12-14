using System;

namespace Cintags.API.Models
{
    public class ReviewTag
    {
        public Guid ReviewTagId { get; set; }
        public Guid ReviewId { get; set; }
        public Guid TagId { get; set; }
        
        // Navigation properties
        public Review? Review { get; set; }
        public Tag? Tag { get; set; }
    }
}