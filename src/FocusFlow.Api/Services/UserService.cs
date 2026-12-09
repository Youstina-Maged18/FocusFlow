using FocusFlow.Api.Data;
using FocusFlow.Api.DTOs.AuthDTOs;
using FocusFlow.Api.DTOs.UserDTOs;
using FocusFlow.Api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
namespace FocusFlow.Api.Services {
    public interface IUserService {
        Task<AuthResponseDto> RegisterAsync(CreateUserDto dto);
        Task<AuthResponseDto?> LoginAsync(LoginRequestDto dto);
        Task<UserResponseDto?> GetUserByIdAsync(long id);
    }

    public class UserService : IUserService {
        private readonly AppDbContext _context;
        private readonly UserManager<User> _userManager;
        private readonly IJwtTokenService _jwtTokenService;

        public UserService(
            AppDbContext context,
            UserManager<User> userManager,
            IJwtTokenService jwtTokenService) {
            _context = context;
            _userManager = userManager;
            _jwtTokenService = jwtTokenService;
        }

        public async Task<AuthResponseDto> RegisterAsync(CreateUserDto dto) {
            var name = dto.Name.Trim();
            var email = dto.Email.Trim().ToLowerInvariant();
            var timezone = dto.TimeZone.Trim();

            var existingUser = await _userManager.FindByEmailAsync(email);
            if (existingUser is not null) {
                throw new InvalidOperationException("Email is already in use.");
            }

            var user = new User {
                UserName = email,
                Email = email,
                Name = name,
                TimeZone = timezone,
                CreatedAt = DateTimeOffset.UtcNow,
                UpdatedAt = DateTimeOffset.UtcNow
            };

            var result = await _userManager.CreateAsync(user, dto.Password);

            if (!result.Succeeded) {
                var message = string.Join(
                    " ",
                    result.Errors.Select(e => e.Description));

                throw new ArgumentException(message);
            }

            return CreateAuthResponse(user);
        }

        public async Task<AuthResponseDto?> LoginAsync(LoginRequestDto dto) {
            var email = dto.Email.Trim().ToLowerInvariant();

            var user = await _userManager.FindByEmailAsync(email);
            if (user is null) {
                return null;
            }

            var passwordIsValid = await _userManager.CheckPasswordAsync(
                user,
                dto.Password);

            if (!passwordIsValid) {
                return null;
            }

            return CreateAuthResponse(user);
        }

        public async Task<UserResponseDto?> GetUserByIdAsync(long id) {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return null;

            return MapToResponse(user);
        }

        private AuthResponseDto CreateAuthResponse(User user) {
            var (token, expiresAt) = _jwtTokenService.CreateToken(user);

            return new AuthResponseDto {
                Token = token,
                ExpiresAt = expiresAt,
                User = MapToResponse(user)
            };
        }

        private static UserResponseDto MapToResponse(User user) {
            return new UserResponseDto {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email ?? string.Empty,
                TimeZone = user.TimeZone
            };
        }
    }
}
