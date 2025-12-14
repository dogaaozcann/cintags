using Cintags.API.DTOs.Auth;
using Cintags.API.Helpers;
using Cintags.API.Models;
using Cintags.API.Repositories.Interfaces;
using Cintags.API.Services.Interfaces;

namespace Cintags.API.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly PasswordHasher _passwordHasher;
        private readonly JwtTokenGenerator _jwtTokenGenerator;

        public AuthService(
            IUserRepository userRepository,
            PasswordHasher passwordHasher,
            JwtTokenGenerator jwtTokenGenerator)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _jwtTokenGenerator = jwtTokenGenerator;
        }

        public async Task<AuthResponseDto> RegisterAsync(RegisterDto registerDto)
        {
            if (await _userRepository.ExistsByUsernameAsync(registerDto.Username))
            {
                throw new InvalidOperationException("Username already exists");
            }

            if (await _userRepository.ExistsByEmailAsync(registerDto.Email))
            {
                throw new InvalidOperationException("Email already exists");
            }

            var user = new User
            {
                UserId = Guid.NewGuid(),
                FirstName = registerDto.FirstName,
                LastName = registerDto.LastName,
                Username = registerDto.Username,
                Email = registerDto.Email,
                PasswordHash = _passwordHasher.HashPassword(registerDto.Password),
                ProfileColor = "#6366f1", // Default color
                CreatedAt = DateTime.UtcNow
            };

            await _userRepository.CreateAsync(user);

            var token = _jwtTokenGenerator.GenerateToken(user);
            var expiresAt = _jwtTokenGenerator.GetTokenExpiry();

            return new AuthResponseDto
            {
                Token = token,
                ExpiresAt = expiresAt,
                User = await MapToUserDtoAsync(user)
            };
        }

        public async Task<AuthResponseDto> LoginAsync(LoginDto loginDto)
        {
            var user = await _userRepository.GetByUsernameOrEmailAsync(loginDto.UsernameOrEmail);

            if (user == null)
            {
                throw new UnauthorizedAccessException("Invalid username/email or password");
            }

            if (!_passwordHasher.VerifyPassword(loginDto.Password, user.PasswordHash ?? string.Empty))
            {
                throw new UnauthorizedAccessException("Invalid username/email or password");
            }

            var token = _jwtTokenGenerator.GenerateToken(user);
            var expiresAt = _jwtTokenGenerator.GetTokenExpiry();

            return new AuthResponseDto
            {
                Token = token,
                ExpiresAt = expiresAt,
                User = await MapToUserDtoAsync(user)
            };
        }

        public async Task<UserDto?> GetCurrentUserAsync(Guid userId)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            return user != null ? await MapToUserDtoAsync(user) : null;
        }

        private async Task<UserDto> MapToUserDtoAsync(User user)
        {
            var reviewCount = await _userRepository.GetReviewCountAsync(user.UserId);
            var watchedCount = await _userRepository.GetWatchedCountAsync(user.UserId);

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