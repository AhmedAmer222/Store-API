using StoreDataAccess.Repositories.ProductReposetories;
using StoreDataAccess.DTOs.ProductDTOs;

namespace StoreBusiness.ProductServices
{
    public class ProductService : IProductService
    {
        private readonly IProductRepo _productRepo;

        public ProductService(IProductRepo productRepo)
        {
            _productRepo = productRepo;
        }

        public async Task<ProductDetailsDTO?> GetProductAsync(int id)
        {
            return await _productRepo.GetProductAsync(id);
        }

        public async Task<List<ProductCardDetailsDTO>> GetAllProductsForCategoryAsync(int categoryId, int pageNumber, int pageSize)
        {
            return await _productRepo.GetAllProductsForCategoryAsync(categoryId, pageNumber, pageSize);
        }
        public async Task<List<ProductCardDetailsDTO>> GetAllProductsForDashboardAsync(int pageNumber, int pageSize)
        {
            return await _productRepo.GetAllProductsForDashboardAsync(pageNumber, pageSize);
        }
        public async Task<List<ProductCardDetailsDTO>> GetProductsByCategoryForHomeSliderAsync(int categoryId, int sliderSize)
        {
            return await _productRepo.GetProductsByCategoryForHomeSliderAsync(categoryId, sliderSize);
        }

        public async Task<List<ProductSearchCardDTO>> SearchForProductsAsync(string name)
        {
            return await _productRepo.SearchForProductsAsync(name);
        }

        public async Task<int> AddProductAsync(AddProductDTO newProduct)
        {
            return await _productRepo.AddProductAsync(newProduct);
        }

        public async Task<bool> UpdateProductAsync(int id, UpdateProductDTO updatedProduct)
        {
            return await _productRepo.UpdateProductAsync(id, updatedProduct);
        }

        public async Task<bool> DeleteProductAsync(int id)
        {
            return await _productRepo.DeleteProductAsync(id);
        }
    }
}
