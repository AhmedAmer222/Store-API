using StoreDataAccess.DTOs.ProductDTOs;
using StoreDataAccess.Models;

namespace StoreDataAccess.Repositories.ProductReposetories
{
    public interface IProductRepo
    {
        public Task<ProductDetailsDTO?> GetProductAsync(int id);
        public Task<bool> IsProductExistAsync(int productId);
        public Task<List<ProductCardDetailsDTO>> GetAllProductsForCategoryAsync(int categoryId, int pageNumber, int pageSize);
        public Task<List<ProductCardDetailsDTO>> GetAllProductsForDashboardAsync(int PageNumber, int PageSize);
        public Task<List<ProductCardDetailsDTO>> GetProductsByCategoryForHomeSliderAsync(int categoryId, int SliderSize);

        public Task<List<ProductSearchCardDTO>> SearchForProductsAsync(string name);

        public Task<int> AddProductAsync(AddProductDTO newProduct);

        public Task<bool> UpdateProductAsync(int id, UpdateProductDTO updatedProduct);
        
        public Task<bool> DeleteProductAsync(int id);
    }
}
