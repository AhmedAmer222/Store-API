using Azure.Core;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.IdentityModel.Tokens;
using StoreBusiness.TokenServicies;
using StoreBusiness.UserServicies;
using StoreDataAccess.DTOs.TokensDTOs;
using StoreDataAccess.DTOs.UserDTOs;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace StoreAPI.Controllers
{
    [Route("api/Auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly ITokenService _tokeService;

        public AuthController(IUserService userService, ITokenService tokeService)
        {
            _userService = userService;
            _tokeService = tokeService;
        }


        [EnableRateLimiting("AuthLimiter")]
        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody] LoginRequistDTO loginRequist)
        {
            var user = await _userService.Login(loginRequist);

            if (user == null)
            {
                return Unauthorized("Invalid credentials");
            }

            string accessToken = _tokeService.GenerateAccessToken(user);

            string? refreshToken = await _tokeService.AddRefreshTokenAsync(user.UserId);

            if (refreshToken == null)
            {
                return StatusCode(500, "Failed to create refresh token");
            }

            var Tokens = new TokenResponseDTO
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken
            };

            return Ok(Tokens);
        }


        [EnableRateLimiting("AuthLimiter")]
        [HttpPost("Refresh")]
        public async Task<IActionResult> Refresh([FromBody] RefreshTokenRequestDTO request)
        {
            var tokens = await _tokeService.RefreshTokenAsync(
                request.UserId,
                request.RefreshToken);

            if (tokens == null)
            {
                return Unauthorized("Invalid refresh token");
            }

            return Ok(tokens);
        }


        [EnableRateLimiting("AuthLimiter")]
        [HttpPost("Logout")]
        public async Task<IActionResult> Logout([FromBody] LogoutRequestDTO logoutRequest)
        {
            if (logoutRequest.RefreshToken == null || logoutRequest.UserId <= 0)
            {
                return BadRequest();
            }

            bool isRevoked = await _tokeService.RevokeRefreshTokenAsync(logoutRequest.UserId,
                    logoutRequest.RefreshToken);

            if (!isRevoked)
            {
                return StatusCode(500, "Failed to revoke refresh token");
            }

            return Ok("Logged out successfully");
        }



    }
}
