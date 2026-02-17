using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TaskMaster.Contracts.Users;
using TaskMaster.Services.Interfaces;

namespace TaskMaster.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UserController(IUserService userService) : ControllerBase
    {
        private readonly IUserService _userService = userService;


        // ✅ ADMIN ONLY - Get all users
        [HttpGet]
        [Authorize(Roles = "ADMIN")]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _userService.GetAllAsync();
            return Ok(users);
        }

        // ✅ ADMIN ONLY - Get any user by id
        [HttpGet("{id}")]
        [Authorize(Roles = "ADMIN")]
        public async Task<IActionResult> GetUserById(int id)
        {
            var user = await _userService.GetByIdAsync(id);
            return Ok(user);
        }

        // ✅ AUTHENTICATED - Get own profile
        [HttpGet("me")]
        public async Task<IActionResult> GetCurrentUser()
        {
            var userId = GetUserIdFromToken();
            var user = await _userService.GetByIdAsync(userId);
            return Ok(user);
        }

        // ✅ ADMIN ONLY - Create user
        [HttpPost]
        [Authorize(Roles = "ADMIN")]
        public async Task<IActionResult> Create(CreateUserDto dto)
        {
            var createdUser = await _userService.CreateUserAsync(dto);
            return CreatedAtAction(nameof(GetUserById),
                new { id = createdUser.Id },
                createdUser);
        }

        // ✅ AUTHENTICATED - Update own profile
        [HttpPut("me")]
        public async Task<IActionResult> UpdateCurrentUser(UpdateUserDto dto)
        {
            var userId = GetUserIdFromToken();
            var updatedUser = await _userService.UpdateUserAsync(userId, dto);
            return Ok(updatedUser);
        }

        // ✅ AUTHENTICATED - Change own password
        [HttpPut("change-password")]
        public async Task<IActionResult> ChangePassword(ChangePasswordDto dto)
        {
            var userId = GetUserIdFromToken();
            await _userService.ChangePasswordAsync(userId, dto);
            return Ok(new { message = "Password changed successfully." });
        }

        // ✅ ADMIN ONLY - Update role & active status
        [HttpPut("admin/{id}")]
        [Authorize(Roles = "ADMIN")]
        public async Task<IActionResult> AdminUpdate(int id, AdminUpdateUserDto dto)
        {
            var updatedUser = await _userService.AdminUpdateUserAsync(id, dto);
            return Ok(updatedUser);
        }

        // ✅ ADMIN ONLY - Delete user
        [HttpDelete("{id}")]
        [Authorize(Roles = "ADMIN")]
        public async Task<IActionResult> Delete(int id)
        {
            await _userService.DeleteUserAsync(id);
            return Ok(new { message = "User deleted successfully." });
        }

        private int GetUserIdFromToken()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdClaim))
                throw new UnauthorizedAccessException("Invalid token.");

            return int.Parse(userIdClaim);
        }
    }
}
