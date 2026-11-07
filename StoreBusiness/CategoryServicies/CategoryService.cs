using StoreDataAccess.DTOs.CategoryDTOs;
using StoreDataAccess.Repositories.CategoryRepsetories;

namespace StoreBusiness.CategoryServicies
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepo _categoryRepo;

        public CategoryService(ICategoryRepo categoryRepo)
        {
            _categoryRepo = categoryRepo;
        }

        public async Task<CategoryDetailsDTO?> GetCategoryByIdAsync(int categoryId)
        {
            return await _categoryRepo.GetCategoryByIdAsync(categoryId);
        }

        public async Task<List<CategoryDetailsDTO>> GetAllCategoriesAsync()
        {
            return await _categoryRepo.GetAllCategoriesAsync();
        }

        public async Task<int> AddNewCategoryAsync(AddCategoryDTO category)
        {
            return await _categoryRepo.AddNewCategoryAsync(category);
        }

        public async Task<bool> UpdateCategoryAsync(int categoryId, UpdateCategoryDTO category)
        {
            return await _categoryRepo.UpdateCategoryAsync(categoryId, category);
        }

        public async Task<bool> DeleteCategoryAsync(int categoryId)
        {
            return await _categoryRepo.DeleteCategoryAsync(categoryId);
        }
    }
}

      
