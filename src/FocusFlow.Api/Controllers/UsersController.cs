using FocusFlow.Api.DTOs.AuthDTOs;
using FocusFlow.Api.DTOs.UserDTOs;
using FocusFlow.Api.Extensions;
using FocusFlow.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FocusFlow.Api.Controllers {
    [ApiController]
    [Route("users")]
    [Authorize]
    public class UsersController : ControllerBase {
        private readonly IUserService _userService;

        public UsersController(IUserService userService) {
            _userService = userService;
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<ActionResult<AuthResponseDto>> Create([FromBody] CreateUserDto dto) {
            try {
                var result = await _userService.RegisterAsync(dto);
                return CreatedAtAction(
                    nameof(GetUserById),
                    new { id = result.User.Id },
                    result);
            }
            catch (InvalidOperationException ex) {
                return Conflict(new { message = ex.Message });
            }
            catch (ArgumentException ex) {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("me")]
        public async Task<ActionResult<UserResponseDto>> GetCurrentUser() {
            var user = await _userService.GetUserByIdAsync(User.GetUserId());
            if (user == null) {
                return NotFound(new { message = "User not found" });
            }

            return Ok(user);
        }

        [HttpGet("{id:long}")]
        public async Task<ActionResult<UserResponseDto>> GetUserById([FromRoute] long id) {
            if (User.GetUserId() != id) {
                return Forbid();
            }

            var user = await _userService.GetUserByIdAsync(id);
            if (user == null) {
                return NotFound(new { message = "User not found" });
            }

            return Ok(user);
        }
    }
}
