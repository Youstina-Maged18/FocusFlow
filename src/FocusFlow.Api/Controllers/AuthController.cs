using FocusFlow.Api.DTOs.AuthDTOs;
using FocusFlow.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FocusFlow.Api.Controllers {
    [ApiController]
    [Route("auth")]
    public class AuthController : ControllerBase {
        private readonly IUserService _userService;

        public AuthController(IUserService userService) {
            _userService = userService;
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<ActionResult<AuthResponseDto>> Login(
            [FromBody] LoginRequestDto dto) {
            var result = await _userService.LoginAsync(dto);

            if (result is null) {
                return Unauthorized(new {
                    message = "Invalid email or password."
                });
            }

            return Ok(result);
        }
    }
}
