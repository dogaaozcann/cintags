using Cintags.API.DTOs.Auth;
using Cintags.API.DTOs.Film;
using Cintags.API.DTOs.Review;
using Cintags.API.DTOs.Tag;

namespace Cintags.API.Services.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponseDto> RegisterAsync(RegisterDto registerDto);
        Task<AuthResponseDto> LoginAsync(LoginDto loginDto);
        Task<UserDto?> GetCurrentUserAsync(Guid userId);
    }
}
