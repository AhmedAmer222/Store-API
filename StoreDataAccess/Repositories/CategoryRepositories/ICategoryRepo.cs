using StoreDataAccess.DTOs.CategoryDTOs;

namespace StoreDataAccess.Repositories.CategoryRepsetories
{
    public interface ICategoryRepo
    {
        public Task<CategoryDetailsDTO?> GetCategoryByIdAsync(int categoryId);

        public Task<List<CategoryDetailsDTO>> GetAllCategoriesAsync();

        public Task<int> AddNewCategoryAsync(AddCategoryDTO category);

        public Task<bool> UpdateCategoryAsync(int categoryId, UpdateCategoryDTO category);

        public Task<bool> DeleteCategoryAsync(int categoryId);
    }
}
