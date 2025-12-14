using System.ComponentModel.DataAnnotations;

namespace Cintags.API.DTOs.Auth
{
    public class UserDto
    {
        public Guid UserId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string ProfileColor { get; set; } = "#ffb8bf";
        public DateTime CreatedAt { get; set; }
        public int ReviewCount { get; set; }
        public int WatchedCount { get; set; }
    }
}