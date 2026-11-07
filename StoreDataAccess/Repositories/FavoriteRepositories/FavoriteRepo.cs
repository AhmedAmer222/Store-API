using Microsoft.EntityFrameworkCore;
using StoreDataAccess.DTOs.FavoriteDTOs;
using StoreDataAccess.Models;

namespace StoreDataAccess.Repositories.FavoriteRepositories
{
    public class FavoriteRepo : IFavoriteRepo
    {
        private readonly StoreDbContext _context;

        public FavoriteRepo(StoreDbContext context) 
        {
            _context = context;
        }


        public async Task<FavoriteDetailsDTO?> GetFavoriteItemsAsync(int userId)
        {
            var Favorite = await _context.Favorites
                           .AsNoTracking()
                           .Where(f => f.UserId == userId)
                           .Select(f => new FavoriteDetailsDTO
                           {
                               FavoriteId = f.FavoriteId,
                               favoriteItems = f.FavoriteItems.Select(item => new FavoriteItemDTO
                               {
                                   ProductId = item.ProductId,
                                   ProductName = item.Product.ProductName,
                                   Price = item.Product.Price,
                                   Description = item.Product.Description
                               }).ToList()
                           })
                           .FirstOrDefaultAsync();

            return Favorite;
        }

        public async Task<bool> AddItemToFavoritesAsync(int userId, int productId)
        {
            var favorite = await _context.Users
                                .Where(u => u.UserId == userId)
                                .Select(u => new
                                {
                                    UserId = u.UserId,
                                    FavoriteId = u.Favorite == null ? 0 : u.Favorite.FavoriteId
                                })
                                .FirstOrDefaultAsync();

            if (favorite == null)
            {
                return false;
            }

            if (favorite.FavoriteId == 0)
            {
                var Favorite = new Favorite
                {
                    UserId = favorite.UserId,
                    FavoriteItems = new List<FavoriteItem>
                    {
                        new FavoriteItem { ProductId = productId }
                    }
                };

                _context.Favorites.Add(Favorite);
                await _context.SaveChangesAsync();
                return true;
            }

            var IsItemInFavorites = await _context.FavoriteItems
                .AnyAsync(f => f.Favorite.UserId == userId && f.ProductId == productId);

            if (IsItemInFavorites)
            {
                return true;
            }

            var favoriteItem = new FavoriteItem
            {
                FavoriteId = favorite.FavoriteId,
                ProductId = productId
            };

            await _context.FavoriteItems.AddAsync(favoriteItem);
            await _context.SaveChangesAsync();

            return true;
        }


        public async Task<bool> RemoveItemFromFavoritesAsync(int userId, int productId)
        {
            var product = await _context.Favorites
                                .Where(f => f.UserId == userId)
                                .SelectMany(f => f.FavoriteItems)
                                .FirstOrDefaultAsync(p => p.ProductId == productId);

            if (product == null)
            {
                return true;
            }

            _context.FavoriteItems.Remove(product);
            await _context.SaveChangesAsync();
            return true;
        }



        public async Task<bool> ClearFavoritesAsync(int userId)
        {
            var Favorite = await _context.Favorites.FirstOrDefaultAsync(f => f.UserId == userId);

            if (Favorite == null)
            {
                return false;
            }

            await _context.FavoriteItems
                  .Where(f => f.FavoriteId == Favorite.FavoriteId)
                  .ExecuteDeleteAsync();

            return true;
        }







    }

}
