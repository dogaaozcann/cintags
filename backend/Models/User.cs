using System;
using System.Collections.Generic;

namespace Cintags.API.Models
{
    public class User
    {
        public Guid UserId { get; set; }
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required string Username { get; set; }
        public string? PasswordHash { get; set; }

        public required string Email { get; set; }
        public string ProfileColor { get; set; } = "#ffb8bf"; 
        public DateTime CreatedAt { get; set; }

        public readonly ICollection<Review>? Reviews;
#pragma warning disable CS8603 // Possible null reference return.
        public ICollection<Review> GetReviews() { return Reviews; }
#pragma warning restore CS8603 // Possible null reference return.
    
        public readonly ICollection<ReviewLike>? ReviewLikes;
#pragma warning disable CS8603 // Possible null reference return.
        public ICollection<ReviewLike> GetReviewLikes() { return ReviewLikes; }
#pragma warning restore CS8603 // Possible null reference return.
    }
}