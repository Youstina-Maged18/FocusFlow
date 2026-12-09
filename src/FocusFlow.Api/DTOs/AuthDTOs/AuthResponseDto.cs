using FocusFlow.Api.DTOs.UserDTOs;

namespace FocusFlow.Api.DTOs.AuthDTOs {
    public class AuthResponseDto {
        public string Token { get; set; } = string.Empty;
        public DateTimeOffset ExpiresAt { get; set; }
        public UserResponseDto User { get; set; } = new();
    }
}
