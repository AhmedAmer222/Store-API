using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using StoreBusiness.CategoryServicies;
using StoreDataAccess.DTOs.CategoryDTOs;

namespace StoreAPI.Controllers
{
    [Route("api/Category")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _categoryService;

        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }


        [Authorize(Roles = "Admin")]
        [EnableRateLimiting("AdminLimiter")]
        [HttpGet]
        public async Task<IActionResult> GetAllCategories()
        {
            var categories = await _categoryService.GetAllCategoriesAsync();

            return Ok(categories);
        }

        [Authorize]
        [EnableRateLimiting("ApiLimiter")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCategoryById(int id)
        {
            var category = await _categoryService.GetCategoryByIdAsync(id);

            if (category == null)
            {
                return NotFound();
            }
            return Ok(category);
        }

        [Authorize (Roles ="Admin")]
        [EnableRateLimiting("AdminLimiter")]
        [HttpPost("AddCategory")]
        public async Task<IActionResult> CreateCategory([FromBody] AddCategoryDTO category)
        {
            int NewCategoryID = await _categoryService.AddNewCategoryAsync(category);

            if (NewCategoryID == 0)
                return BadRequest("Category creation failed.");

            return CreatedAtAction(nameof(GetCategoryById), new { id = NewCategoryID }, NewCategoryID);
        }

        [Authorize(Roles = "Admin")]
        [EnableRateLimiting("AdminLimiter")]
        [HttpPut("Update/{categoryId}")]
        public async Task<IActionResult> UpdateCategory(int categoryId, [FromBody] UpdateCategoryDTO category)
        {
            bool isUpdated = await _categoryService.UpdateCategoryAsync(categoryId, category);
            
            if (!isUpdated)
                return NotFound("Category not found or update failed.");

            return NoContent();
        }

        [Authorize(Roles = "Admin")]
        [EnableRateLimiting("AdminLimiter")]
        [HttpDelete("Delete/{categoryId}")]
        public async Task<IActionResult> DeleteCategory(int categoryId)
        {
            bool isDeleted = await _categoryService.DeleteCategoryAsync(categoryId);

            if (!isDeleted)
                return NotFound("Category not found or delete failed.");

            return NoContent();
        }

    }
}
