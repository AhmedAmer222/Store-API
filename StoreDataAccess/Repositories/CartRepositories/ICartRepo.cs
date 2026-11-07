using StoreDataAccess.DTOs.CartDTOs;

namespace StoreDataAccess.Repositories.CartRepositories
{
    public interface ICartRepo
    {
        public Task<CartDetailsDTO> GetCartAsync(int userId);

        public Task<bool> AddItemToCartAsync(AddCartItemDTO item);

        public Task<bool> RemoveItemFromCartAsync(int userId, int productId);

        public Task<bool> UpdateItemQuantityAsync(UpdateCartItemDTO item);

        public Task<bool> ClearCartItemsAsync(int userId);
    }
}
