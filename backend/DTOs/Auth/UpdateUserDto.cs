using System.ComponentModel.DataAnnotations;

namespace Cintags.API.DTOs.Auth
{
    public class UpdateUserDto
    {
        [StringLength(50, MinimumLength = 2)]
        public string? FirstName { get; set; }

        [StringLength(50, MinimumLength = 2)]
        public string? LastName { get; set; }

        [RegularExpression("^#([A-Fa-f0-9]{6}|[A-Fa-f0-9]{3})$", ErrorMessage = "Invalid color format")]
        public string? ProfileColor { get; set; }
    }
}