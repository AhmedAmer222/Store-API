using StoreDataAccess.DTOs.FavoriteDTOs;
using StoreDataAccess.Models;

namespace StoreDataAccess.Repositories.FavoriteRepositories
{
    public interface IFavoriteRepo
    {

        public Task<FavoriteDetailsDTO?> GetFavoriteItemsAsync(int userId);

        public Task<bool> AddItemToFavoritesAsync(int userId, int productId);

        public Task<bool> RemoveItemFromFavoritesAsync(int userId, int productId);

        public Task<bool> ClearFavoritesAsync(int userId);
    }
}
