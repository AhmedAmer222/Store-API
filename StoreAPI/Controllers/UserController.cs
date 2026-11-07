using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using StoreBusiness.UserServicies;
using StoreDataAccess.DTOs.UserDTOs;

namespace StoreAPI.Controllers
{
    [Route("api/User")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IAuthorizationService _authorizationService;

        public UserController(IUserService userService, IAuthorizationService authorizationService)
        {
            _userService = userService;
            _authorizationService = authorizationService;
        }


        [Authorize]
        [EnableRateLimiting("ApiLimiter")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById(int userId)
        {
            var authResult = await _authorizationService.AuthorizeAsync(
                       User,
                       userId,
                       "UserOwnerOrAdmin");


            if (!authResult.Succeeded)
                return Forbid(); // 403

            var user = await _userService.GetUserByIdAsync(userId);
            if (user == null)
            {
                return NotFound();
            }

           

            return Ok(user);
        }


        [Authorize(Roles = "Admin")]
        [EnableRateLimiting("AdminLimiter")]
        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _userService.GetAllUsersAsync();
            
            return Ok(users);
        }


        [EnableRateLimiting("ApiLimiter")]
        [HttpPost]
        public async Task<IActionResult> Register([FromBody] AddUserDTO user)
        {
            var userID = await _userService.CreateUserAsync(user);

            if (userID <= 0)
            {
                return BadRequest("Failed to add user");
            }

            return CreatedAtAction(nameof(GetUserById), new { id = userID }, userID);
        }



        [Authorize(Roles = "Admin")]
        [EnableRateLimiting("AdminLimiter")]
        [HttpPut("Block/{userId}")]
        public async Task<IActionResult> BlockUser(int userId)
        {
            bool isBlocked = await _userService.BlockUserAsync(userId);

            if (!isBlocked)
            {
                return BadRequest("Faild to block user");
            }

            return NoContent();
        }

        
        
        [Authorize(Roles = "Admin")]
        [EnableRateLimiting("AdminLimiter")]
        [HttpPut("UnBlock/{userId}")]
        public async Task<IActionResult> UnBlockUser(int userId)
        {
            bool isUnblocked = await _userService.UnBlockUserAsync(userId);

            if (!isUnblocked)
            {
                return BadRequest("Faild to unblock user");
            }

            return NoContent();
        }


        
        [Authorize]
        [EnableRateLimiting("ApiLimiter")]
        [HttpPut("{userId}")]
        public async Task<IActionResult> EditProfile(int userId, UpdateUserDTO updatedUser)
        {
            var authResult = await _authorizationService.AuthorizeAsync(
                    User,
                    userId,
                    "UserOwnerOrAdmin");


            if (!authResult.Succeeded)
                return Forbid(); // 403

            bool isUpdated = await _userService.UpdateUserAsync(userId, updatedUser);

            if (!isUpdated)
            {
                return BadRequest("Faild to update user");
            }

            return NoContent();
        }


        [Authorize]
        [EnableRateLimiting("ApiLimiter")]
        [HttpPut("{userId}/ChangePassword")]
        public async Task<IActionResult> ChangePassword(int userId, ChangePasswordDTO changePasswordDTO)
        {
            var authResult = await _authorizationService.AuthorizeAsync(
                    User,
                    userId,
                    "UserOwnerOrAdmin");


            if (!authResult.Succeeded)
                return Forbid(); // 403

            bool isUpdated = await _userService.ChangePasswordAsync(userId, changePasswordDTO);

            if (!isUpdated)
            {
                return BadRequest("Faild to cahnge user password");
            }

            return NoContent();
        }

    }
}
