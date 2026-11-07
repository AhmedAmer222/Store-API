using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using StoreBusiness.CartServicies;
using StoreDataAccess.DTOs.CartDTOs;
using StoreDataAccess.Models;

namespace StoreAPI.Controllers
{
    [Route("api/Cart")]
    [ApiController]
    public class CartController : ControllerBase
    {
        private readonly ICartService _cartService;
        private readonly IAuthorizationService _authorizationService;

        public CartController(ICartService cartService,IAuthorizationService authorizationService)
        {
            _cartService = cartService;
            _authorizationService = authorizationService;
        }


        [Authorize]
        [EnableRateLimiting("ApiLimiter")]
        [HttpGet("{userId}")]
        public async Task<IActionResult> GetCart(int userId)
        {
            var authResult = await _authorizationService.AuthorizeAsync(
                       User,
                       userId,
                       "UserOwnerOrAdmin");


            if (!authResult.Succeeded)
                return Forbid(); // 403

            var cart = await _cartService.GetCartAsync(userId);
            
            if (cart == null)
                return NotFound();

            return Ok(cart);
        }


        [Authorize]
        [EnableRateLimiting("ApiLimiter")]
        [HttpPost("Add")]
        public async Task<IActionResult> AddToCart([FromBody] AddCartItemDTO cartItem)
        {
           var authResult = await _authorizationService.AuthorizeAsync(
           User,
           cartItem.UserId,
           "UserOwnerOrAdmin");


            if (!authResult.Succeeded)
                return Forbid(); // 403

            if (! (await _cartService.AddItemToCartAsync(cartItem)) )
            {
                return BadRequest("Failed to add item to cart.");
            }

            return Ok();
        }



        [Authorize]
        [EnableRateLimiting("ApiLimiter")]
        [HttpDelete("Remove")]
        public async Task<IActionResult> RemoveFromCart(int userId, int productId)
        {
            var authResult = await _authorizationService.AuthorizeAsync(
                User,
                userId,
                "UserOwnerOrAdmin");


            if (!authResult.Succeeded)
                return Forbid(); // 403

            if (! (await _cartService.RemoveItemFromCartAsync(userId, productId)) )
            {
                return BadRequest("Failed to remove item from cart.");
            }

            return NoContent();
        }

        [Authorize]
        [EnableRateLimiting("ApiLimiter")]
        [HttpDelete("Clear")]
        public async Task<IActionResult> ClearCart(int userId)
        {
            var authResult = await _authorizationService.AuthorizeAsync(
                User,
                userId,
                "UserOwnerOrAdmin");


            if (!authResult.Succeeded)
                return Forbid(); // 403

            if (! (await _cartService.ClearCartItemsAsync(userId)) )
            {
                return BadRequest("Failed to clear cart.");
            }

            return NoContent();
        }


        [Authorize]
        [EnableRateLimiting("ApiLimiter")]
        [HttpPut("UpdateQuantity")]
        public async Task<IActionResult> UpdateItemQuantity([FromBody] UpdateCartItemDTO cartItem)
        {
            var authResult = await _authorizationService.AuthorizeAsync(
                User,
                cartItem.UserId,
                "UserOwnerOrAdmin");


            if (!authResult.Succeeded)
                return Forbid(); // 403


            if (!(await _cartService.UpdateItemQuantityAsync(cartItem)))
            {
                return BadRequest("Failed to update item quantity.");
            }
            return NoContent();
        }
    }
}
