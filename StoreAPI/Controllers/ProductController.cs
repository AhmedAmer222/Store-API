using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore.Infrastructure.Internal;
using StoreBusiness.ProductServices;
using StoreDataAccess.DTOs.ProductDTOs;

namespace StoreAPI.Controllers
{
    [Route("api/Product")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }


        [Authorize]
        [EnableRateLimiting("ApiLimiter")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetProduct(int id)
        {
            var product = await _productService.GetProductAsync(id);
            if (product == null)
            {
                return NotFound();
            }
            return Ok(product);
        }


        [EnableRateLimiting("ApiLimiter")]
        [HttpGet("CategoryProducts/{categoryId}")]
        public async Task<IActionResult> GetAllProductsForCategory(int categoryId, int pageNumber, int pageSize)
        {
            //if (find category first)
            //{

            //}


            var products = await _productService.GetAllProductsForCategoryAsync(categoryId, pageNumber, pageSize);

            return Ok(products);
        }


        [Authorize(Roles = "Admin")]
        [EnableRateLimiting("AdminLimiter")]
        [HttpGet("Products")]
        public async Task<IActionResult> GetAllProductsForDashboard(int pageNumber, int pageSize)
        {
            var products = await _productService.GetAllProductsForDashboardAsync(pageNumber, pageSize);
            
            return Ok(products);
        }


        [EnableRateLimiting("ApiLimiter")]
        [HttpGet("SliderProducts/{categoryId}")]
        public async Task<IActionResult> GetProductsByCategoryForHomeSlider(int categoryId, int sliderSize)
        {
            var products = await _productService.GetProductsByCategoryForHomeSliderAsync(categoryId, sliderSize);

            return Ok(products);
        }



        [EnableRateLimiting("ApiLimiter")]
        [HttpGet("Search")]
        public async Task<IActionResult> SearchForProducts(string name)
        {
            var products = await _productService.SearchForProductsAsync(name);

            return Ok(products);
        }



        [Authorize(Roles = "Admin")]
        [EnableRateLimiting("AdminLimiter")]
        [HttpPost("AddProduct")]
        public async Task<IActionResult> AddProduct([FromBody] AddProductDTO newProduct)
        {
            var productId = await _productService.AddProductAsync(newProduct);

            if (productId == 0)
                return BadRequest("Failed to add product.");

            return CreatedAtAction(nameof(GetProduct), new { id = productId }, productId);
        }


        [Authorize(Roles = "Admin")]
        [EnableRateLimiting("AdminLimiter")]
        [HttpPut("UpdateProduct/{id}")]
        public async Task<IActionResult> UpdateProduct(int id, [FromBody] UpdateProductDTO updatedProduct)
        {
            var success = await _productService.UpdateProductAsync(id, updatedProduct);
            if (!success)
                return BadRequest("Failed to update product.");

            return NoContent();
        }


        [Authorize(Roles = "Admin")]
        [EnableRateLimiting("AdminLimiter")]
        [HttpDelete("DeleteProduct/{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var success = await _productService.DeleteProductAsync(id);
            
            if (!success)
                return BadRequest("Failed to delete product.");

            return NoContent();
        }

    }
}
