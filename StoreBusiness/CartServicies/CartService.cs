using StoreDataAccess.DTOs.CartDTOs;
using StoreDataAccess.Repositories.CartRepositories;
using StoreDataAccess.Repositories.ProductReposetories;

namespace StoreBusiness.CartServicies
{
    public class CartService : ICartService
    {
        private readonly ICartRepo _cartRepo;
        private readonly IProductRepo _productRepo;

        public CartService(ICartRepo cartRepo, IProductRepo productRepo)
        {
            _cartRepo = cartRepo;
            _productRepo = productRepo;
        }

        public async Task<CartDetailsDTO> GetCartAsync(int userId)
        {
            return await _cartRepo.GetCartAsync(userId);
        }

        public async Task<bool> AddItemToCartAsync(AddCartItemDTO item)
        {
            bool productExists = await _productRepo.IsProductExistAsync(item.ProductId);
            
            if (!productExists)
                return false;

            return await _cartRepo.AddItemToCartAsync(item);
        }

        public async Task<bool> RemoveItemFromCartAsync(int userId, int productId)
        {
            return await _cartRepo.RemoveItemFromCartAsync(userId, productId);
        }

        public async Task<bool> UpdateItemQuantityAsync(UpdateCartItemDTO item)
        {
            return await _cartRepo.UpdateItemQuantityAsync(item);
        }

        public async Task<bool> ClearCartItemsAsync(int userId)
        {
            return await _cartRepo.ClearCartItemsAsync(userId);
        }


    }
}
