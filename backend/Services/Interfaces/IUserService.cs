using Cintags.API.DTOs.Auth;
using Cintags.API.DTOs.Film;
using Cintags.API.DTOs.Review;
using Cintags.API.DTOs.Tag;

namespace Cintags.API.Services.Interfaces
{
    public interface IUserService
    {
        Task<UserDto?> GetUserByIdAsync(Guid userId);
        Task<UserDto?> GetUserByUsernameAsync(string username);
        Task<List<UserDto>> SearchUsersByUsernameAsync(string username);
        Task<List<UserDto>> GetAllUsersAsync();
        Task<UserDto?> UpdateUserAsync(Guid userId, UpdateUserDto updateUserDto);
        Task<bool> DeleteUserAsync(Guid userId);
        Task<int> GetUserReviewCountAsync(Guid userId);
        Task<int> GetUserWatchedCountAsync(Guid userId);
    }
}