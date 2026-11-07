using StoreDataAccess.DTOs.FavoriteDTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace StoreBusiness.FavoriteSevicies
{
    public interface IFavoriteService
    {
        public Task<FavoriteDetailsDTO?> GetFavoriteItemsAsync(int userId);

        public Task<bool> AddItemToFavoritesAsync(int userId, int productId);

        public Task<bool> RemoveItemFromFavoritesAsync(int userId, int productId);

        public Task<bool> ClearFavoritesAsync(int userId);
    }
}
