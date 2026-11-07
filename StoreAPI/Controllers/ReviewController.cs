using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using StoreBusiness.ReviewServicies;
using StoreDataAccess.DTOs.ReviewDTOs;

namespace StoreAPI.Controllers
{
    [Route("api/Review")]
    [ApiController]
    public class ReviewController : ControllerBase
    {
        private readonly IReviewService _reviewService;

        public ReviewController(IReviewService reviewService)
        {
            _reviewService = reviewService;
        }


        [Authorize(Roles = "Admin")]
        [EnableRateLimiting("AdminLimiter")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetReviewById(int id)
        {
            var review = await _reviewService.GetReviewByIdAsync(id);
           
            if (review == null)
            {
                return NotFound();
            }

            return Ok(review);
        }


        [Authorize(Roles = "Admin")]
        [EnableRateLimiting("AdminLimiter")]
        [HttpGet]   
        public async Task<IActionResult> GetAllReviews()
        {
            var reviews = await _reviewService.GetAllReviewsAsync();
            
            return Ok(reviews);
        }



        [EnableRateLimiting("ApiLimiter")]
        [HttpGet("product/{productId}")]
        public async Task<IActionResult> GetAllProductReviews(int productId)
        {
            var reviews = await _reviewService.GetAllProductReviewsAsync(productId);
           
            return Ok(reviews);
        }



        [Authorize(Roles = "Admin")]
        [EnableRateLimiting("AdminLimiter")]
        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetAllUserReviews(int userId)
        {
            var reviews = await _reviewService.GetAllUserReviewsAsync(userId);
           
            return Ok(reviews);
        }



        [Authorize]
        [EnableRateLimiting("ApiLimiter")]
        [HttpPost]
        public async Task<IActionResult> AddReview([FromBody] AddReviewDTO review)
        {         
            var id = await _reviewService.AddReviewAsync(review);

            if (id == 0)
            {
                return BadRequest("Failed to add review.");
            }

            return CreatedAtAction(nameof(GetReviewById), new { id }, review);
        }


        [Authorize]
        [EnableRateLimiting("ApiLimiter")]
        [HttpPut]
        public async Task<IActionResult> UpdateReview([FromBody] UpdateReviewDTO review)
        {
            var success = await _reviewService.UpdateReviewAsync(review);
           
            if (!success)
            {
                return NotFound();
            }

            return NoContent();
        }


        [Authorize]
        [EnableRateLimiting("ApiLimiter")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteReview(int id)
        {
            var success = await _reviewService.DeleteReviewAsync(id);

            if (!success)
            {
                return NotFound();
            }

            return NoContent();
        }


    }
}
