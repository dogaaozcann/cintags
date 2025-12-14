using Cintags.API.DTOs.Auth;
using Cintags.API.Repositories.Interfaces;
using Cintags.API.Services.Interfaces;

namespace Cintags.API.Services.Implementations
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<UserDto?> GetUserByIdAsync(Guid userId)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null) return null;

            var reviewCount = await _userRepository.GetReviewCountAsync(userId);
            var watchedCount = await _userRepository.GetWatchedCountAsync(userId);

            return MapToUserDto(user, reviewCount, watchedCount);
        }

        public async Task<UserDto?> GetUserByUsernameAsync(string username)
        {
            var user = await _userRepository.GetByUsernameAsync(username);
            if (user == null) return null;

            var reviewCount = await _userRepository.GetReviewCountAsync(user.UserId);
            var watchedCount = await _userRepository.GetWatchedCountAsync(user.UserId);

            return MapToUserDto(user, reviewCount, watchedCount);
        }

        public async Task<List<UserDto>> SearchUsersByUsernameAsync(string username)
        {
            var users = await _userRepository.SearchByUsernameAsync(username);
            var userDtos = new List<UserDto>();

            foreach (var user in users)
            {
                var reviewCount = await _userRepository.GetReviewCountAsync(user.UserId);
                var watchedCount = await _userRepository.GetWatchedCountAsync(user.UserId);
                userDtos.Add(MapToUserDto(user, reviewCount, watchedCount));
            }

            return userDtos;
        }

        public async Task<List<UserDto>> GetAllUsersAsync()
        {
            var users = await _userRepository.GetAllAsync();
            var userDtos = new List<UserDto>();

            foreach (var user in users)
            {
                var reviewCount = await _userRepository.GetReviewCountAsync(user.UserId);
                var watchedCount = await _userRepository.GetWatchedCountAsync(user.UserId);
                userDtos.Add(MapToUserDto(user, reviewCount, watchedCount));
            }

            return userDtos;
        }

        public async Task<UserDto?> UpdateUserAsync(Guid userId, UpdateUserDto updateUserDto)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null) return null;

            if (!string.IsNullOrEmpty(updateUserDto.FirstName))
                user.FirstName = updateUserDto.FirstName;
            
            if (!string.IsNullOrEmpty(updateUserDto.LastName))
                user.LastName = updateUserDto.LastName;
            
            if (!string.IsNullOrEmpty(updateUserDto.ProfileColor))
                user.ProfileColor = updateUserDto.ProfileColor;

            var updatedUser = await _userRepository.UpdateAsync(user);
            var reviewCount = await _userRepository.GetReviewCountAsync(userId);
            var watchedCount = await _userRepository.GetWatchedCountAsync(userId);

            return MapToUserDto(updatedUser, reviewCount, watchedCount);
        }

        public async Task<bool> DeleteUserAsync(Guid userId)
        {
            return await _userRepository.DeleteAsync(userId);
        }

        public async Task<int> GetUserReviewCountAsync(Guid userId)
        {
            return await _userRepository.GetReviewCountAsync(userId);
        }

        public async Task<int> GetUserWatchedCountAsync(Guid userId)
        {
            return await _userRepository.GetWatchedCountAsync(userId);
        }

        private static UserDto MapToUserDto(Models.User user, int reviewCount, int watchedCount)
        {
            return new UserDto
            {
                UserId = user.UserId,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Username = user.Username,
                Email = user.Email,
                ProfileColor = user.ProfileColor,
                CreatedAt = user.CreatedAt,
                ReviewCount = reviewCount,
                WatchedCount = watchedCount
            };
        }
    }
}