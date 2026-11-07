

using Microsoft.EntityFrameworkCore;
using StoreDataAccess.DTOs.CategoryDTOs;
using StoreDataAccess.Models;

namespace StoreDataAccess.Repositories.CategoryRepsetories
{
    public class CategoryRepo : ICategoryRepo
    {
        private readonly StoreDbContext _context;

        public CategoryRepo(StoreDbContext context)
        {
            _context = context;
        }
        public async Task<CategoryDetailsDTO?> GetCategoryByIdAsync(int categoryId)
        {
            var category = await _context.ProductCategories
                .AsNoTracking()
                .Where(c => c.CategoryId == categoryId)
                .Select(c => new CategoryDetailsDTO
                {
                    CategoryId = c.CategoryId,
                    CategoryName = c.CategoryName
                })
                .FirstOrDefaultAsync();

            return category;
        }

        public async Task<List<CategoryDetailsDTO>> GetAllCategoriesAsync()
        {
            var categories = await _context.ProductCategories
                .AsNoTracking()
                .Select(c => new CategoryDetailsDTO
                {
                    CategoryId = c.CategoryId,
                    CategoryName = c.CategoryName
                })
                .ToListAsync();

            return categories;
        }

        public async Task<int> AddNewCategoryAsync(AddCategoryDTO category)
        {
            var categoryExists = await _context.ProductCategories
                .AnyAsync(c => c.CategoryName == category.CategoryName);

            if (categoryExists)
                return 0; 

            var newCategory = new ProductCategory
            {
                CategoryName = category.CategoryName
            };

            await _context.ProductCategories.AddAsync(newCategory);
           
            await _context.SaveChangesAsync();
            return newCategory.CategoryId;
        }

        public async Task<bool> UpdateCategoryAsync(int categoryId, UpdateCategoryDTO category)
        {
            var existingCategory = await _context.ProductCategories
                .FindAsync(categoryId);

            if (existingCategory == null)
                // || existingCategory.CategoryName.ToLower().Trim() == category.CategoryName.ToLower().Trim())
                return false;

            existingCategory.CategoryName = category.CategoryName;

            int rowsAffected = await _context.SaveChangesAsync();
            return rowsAffected > 0;
        }

        public async Task<bool> DeleteCategoryAsync(int categoryId)
        {
            var category = await _context.ProductCategories.FindAsync(categoryId);
            if (category == null)
                return false;

            _context.ProductCategories.Remove(category);
            int rowsAffected = await _context.SaveChangesAsync();
            return rowsAffected > 0;
        }

    }
}
