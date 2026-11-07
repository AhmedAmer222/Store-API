using StoreDataAccess.DTOs.ProductDTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace StoreBusiness.ProductServices
{
    public interface IProductService
    {
        Task<ProductDetailsDTO?> GetProductAsync(int id);

        Task<List<ProductCardDetailsDTO>> GetAllProductsForCategoryAsync(
            int categoryId, int pageNumber, int pageSize);

        Task<List<ProductCardDetailsDTO>> GetAllProductsForDashboardAsync(
            int pageNumber, int pageSize);

        Task<List<ProductCardDetailsDTO>> GetProductsByCategoryForHomeSliderAsync(
            int categoryId, int sliderSize);

        Task<List<ProductSearchCardDTO>> SearchForProductsAsync(string name);

        Task<int> AddProductAsync(AddProductDTO newProduct);

        Task<bool> UpdateProductAsync(int id, UpdateProductDTO updatedProduct);

        Task<bool> DeleteProductAsync(int id);
    }
}
