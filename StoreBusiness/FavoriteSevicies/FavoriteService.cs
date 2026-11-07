using StoreDataAccess.Repositories.FavoriteRepositories;
using StoreDataAccess.Repositories.ProductReposetories;
using StoreDataAccess.DTOs.FavoriteDTOs;

namespace StoreBusiness.FavoriteSevicies
{
    public class FavoriteService : IFavoriteService
    {
        private readonly IFavoriteRepo _favoriteRepo;
        private readonly IProductRepo _productRepo;

        public FavoriteService(IFavoriteRepo favoriteRepo, IProductRepo productRepo)
        {
            _favoriteRepo = favoriteRepo;
            _productRepo = productRepo;
        }

        public async Task<FavoriteDetailsDTO?> GetFavoriteItemsAsync(int userId)
        {
            return await _favoriteRepo.GetFavoriteItemsAsync(userId);
        }

        public async Task<bool> AddItemToFavoritesAsync(int userId, int productId)
        {
            bool IsProductExist = await _productRepo.IsProductExistAsync(productId);

            if (!IsProductExist)
                return false;

            return await _favoriteRepo.AddItemToFavoritesAsync(userId, productId);
        }


        public async Task<bool> RemoveItemFromFavoritesAsync(int userId, int productId)
        {
            return await _favoriteRepo.RemoveItemFromFavoritesAsync(userId, productId);
        }

        public async Task<bool> ClearFavoritesAsync(int userId)
        {
            return await _favoriteRepo.ClearFavoritesAsync(userId);
        }

    }
}
