using System.ComponentModel.DataAnnotations;

namespace FocusFlow.Api.DTOs.AuthDTOs {
    public class LoginRequestDto {
        [Required]
        [EmailAddress]
        [StringLength(255)]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }
}
