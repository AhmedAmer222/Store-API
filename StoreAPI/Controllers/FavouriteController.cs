using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using StoreBusiness.FavoriteSevicies;
using StoreDataAccess.Models;

namespace StoreAPI.Controllers
{
    [Route("api/Favourite")]
    [ApiController]
    public class FavouriteController : ControllerBase
    {
        private readonly IFavoriteService _favoriteService;
        private readonly IAuthorizationService _authorizationService;

        public FavouriteController(IFavoriteService favoriteService, IAuthorizationService authorizationService)
        {
            _favoriteService = favoriteService;
            _authorizationService = authorizationService;
        }


        [Authorize]
        [EnableRateLimiting("ApiLimiter")]
        [HttpGet("{userId}")]
        public async Task<IActionResult> GetFavourite(int userId)
        {
            var authResult = await _authorizationService.AuthorizeAsync(
                User,
                userId,
                "UserOwnerOrAdmin");


            if (!authResult.Succeeded)
                return Forbid(); // 403

            var favourite = await _favoriteService.GetFavoriteItemsAsync(userId);

            if (favourite == null)
                return NotFound();

            return Ok(favourite);
        }


        [Authorize]
        [EnableRateLimiting("ApiLimiter")]
        [HttpPost("{userId}/{productId}")]
        public async Task<IActionResult> AddItemToFavoritesAsync(int userId, int productId)
        {
            var authResult = await _authorizationService.AuthorizeAsync(
                User,
                userId,
                "UserOwnerOrAdmin");


            if (!authResult.Succeeded)
                return Forbid(); // 403

            if (!(await _favoriteService.AddItemToFavoritesAsync(userId, productId)))
            {
                return BadRequest("Failed to add item to Favourite.");
            }

            return Ok();
        }

        [Authorize]
        [EnableRateLimiting("ApiLimiter")]
        [HttpDelete("{userId}/{productId}")]
        public async Task<IActionResult> RemoveItemFromFavoritesAsync(int userId, int productId)
        {
            var authResult = await _authorizationService.AuthorizeAsync(
                User,
                userId,
                "UserOwnerOrAdmin");


            if (!authResult.Succeeded)
                return Forbid(); // 403

            if (!(await _favoriteService.RemoveItemFromFavoritesAsync(userId, productId)))
            {
                return BadRequest("Failed to remove item from Favourite.");
            }

            return NoContent();
        }


        [Authorize]
        [EnableRateLimiting("ApiLimiter")]
        [HttpDelete("{userId}")]
        public async Task<IActionResult> ClearFavoritesAsync(int userId)
        {
            var authResult = await _authorizationService.AuthorizeAsync(
                User,
                userId,
                "UserOwnerOrAdmin");


            if (!authResult.Succeeded)
                return Forbid(); // 403

            if (!(await _favoriteService.ClearFavoritesAsync(userId)))
            {
                return BadRequest("Failed to clear Favourite items.");
            }

            return NoContent();
        }

    }
}
