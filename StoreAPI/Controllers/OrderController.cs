using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using StoreBusiness.FavoriteSevicies;
using StoreBusiness.OrderServicies;
using StoreDataAccess.DTOs.OrderDTOs;
using StoreDataAccess.Models;

namespace StoreAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IOrderSevice _orderService;
        private readonly IAuthorizationService _authorizationService;

        public OrderController(IOrderSevice orderSevice, IAuthorizationService authorizationService)
        {
            _orderService = orderSevice;
            _authorizationService = authorizationService;
        }


      


        [Authorize]
        [EnableRateLimiting("ApiLimiter")]
        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] AddOrderDTO order)
        {
            var authResult = await _authorizationService.AuthorizeAsync(
                User,
                order.UserId,
                "UserOwnerOrAdmin");


            if (!authResult.Succeeded)
                return Forbid(); // 403

            var newOrderId = await _orderService.CreateOrderAsync(order);

            if (newOrderId == 0)
                return BadRequest("Fails to save order");

            return Ok("Order saves successfully");
        }



        [Authorize]
        [EnableRateLimiting("ApiLimiter")]
        [HttpGet("User/{userId}")]
        public async Task<IActionResult> GetOrdersForUserAsync(int userId)
        {
            var authResult = await _authorizationService.AuthorizeAsync(
                 User,
                 userId,
                 "UserOwnerOrAdmin");

            if (!authResult.Succeeded)
                return Forbid(); // 403

            var orders = await _orderService.GetOrdersForUserAsync(userId);

            return Ok(orders);
        }



        [Authorize(Roles = "Admin")]
        [EnableRateLimiting("AdminLimiter")]
        [HttpGet("Top/{ordersNumber}")]
        public async Task<IActionResult> GetTopOrdersAsync(int ordersNumber)
        {
            var orders = await _orderService.GetTopOrdersAsync(ordersNumber);

            return Ok(orders);
        }


        [Authorize]
        [EnableRateLimiting("ApiLimiter")]
        [HttpGet("{orderId}")]
        public async Task<IActionResult> GetOrderDetailsAsync(int orderId)
        {
            
            var order = await _orderService.GetOrderDetailsAsync(orderId);

            if (order == null)
            {
                return NotFound("Order not found");
            }

            var authResult = await _authorizationService.AuthorizeAsync(
                 User,
                 order.UserId,
                 "UserOwnerOrAdmin");

            if (!authResult.Succeeded)
                return Forbid(); // 403

            return Ok(order);
        }






    }
}
