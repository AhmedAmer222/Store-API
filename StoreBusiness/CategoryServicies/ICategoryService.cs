using StoreDataAccess.DTOs.CategoryDTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace StoreBusiness.CategoryServicies
{
    public interface ICategoryService
    {
        public Task<CategoryDetailsDTO?> GetCategoryByIdAsync(int categoryId);

        public Task<List<CategoryDetailsDTO>> GetAllCategoriesAsync();

        public Task<int> AddNewCategoryAsync(AddCategoryDTO category);

        public Task<bool> UpdateCategoryAsync(int categoryId, UpdateCategoryDTO category);

        public Task<bool> DeleteCategoryAsync(int categoryId);
    }
}
