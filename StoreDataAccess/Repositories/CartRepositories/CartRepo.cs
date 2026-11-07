using Microsoft.EntityFrameworkCore;
using StoreDataAccess.DTOs.CartDTOs;
using StoreDataAccess.Models;

namespace StoreDataAccess.Repositories.CartRepositories
{
    public class CartRepo : ICartRepo
    {
        private readonly StoreDbContext _context;

        public CartRepo(StoreDbContext context)
        {
            _context = context;
        }

        public async Task<CartDetailsDTO?> GetCartAsync(int userId)
        {   
            var CartDetils = await _context.Carts
                .AsNoTracking()
                .Where(c => c.UserId == userId)
                .Select(c => new CartDetailsDTO
                {
                    CartId = c.CartId,
                    CartItems = c.CartItems.Select(ci => new CartItemDTO
                    {
                        ProductId = ci.ProductId,
                        Quantity = ci.Quantity,
                        ProductName = ci.Product.ProductName,
                        Price = ci.Product.Price
                    }).ToList()
                })
                .FirstOrDefaultAsync();

           return CartDetils;
        }
        
        
        public async Task<bool> AddItemToCartAsync(AddCartItemDTO item)
        {
            int rowsAffected = 0;

            var userCart = await _context.Users
                .AsNoTracking()
                .Where(u => u.UserId == item.UserId)
                .Select(u => new
                {
                    UserId = u.UserId,
                    CartId = u.Cart == null ? 0 : u.Cart.CartId
                })
                .FirstOrDefaultAsync();

            if (userCart == null)
                return false;
            
            if (userCart.CartId == 0)
            {
                var newCart = new Cart
                {
                    UserId = item.UserId,
                    CartItems = new List<CartItem>
                    {
                        new CartItem
                        {
                            ProductId = item.ProductId,
                            Quantity = 1
                        }
                    }
                };

                await _context.Carts.AddAsync(newCart);

                rowsAffected = await _context.SaveChangesAsync();
                return rowsAffected > 0;
            }

            var ItemExists = await _context.CartItems
                .AnyAsync(ci => ci.CartId == userCart.CartId && ci.ProductId == item.ProductId);
            
            if (ItemExists)
            {
                return true; // Item already exists in the cart
            }
            
            var newItem = new CartItem
            {
                CartId = userCart.CartId,
                ProductId = item.ProductId,
                Quantity = 1
            };

            await _context.CartItems.AddAsync(newItem);
            rowsAffected = await _context.SaveChangesAsync();
            return rowsAffected > 0;

        }
       
        public async Task<bool> RemoveItemFromCartAsync(int userId, int productId)
        {
            var product = await _context.Carts
                .Where(c => c.UserId == userId)
                .SelectMany(c => c.CartItems)
                .FirstOrDefaultAsync(ci => ci.ProductId == productId);

            if (product == null)
                return true;

            _context.CartItems.Remove(product);

            await _context.SaveChangesAsync();
            return true;
        }
        
        public async Task<bool> UpdateItemQuantityAsync(UpdateCartItemDTO item)
        {
            var cartItem = await _context.Carts
                .Where(c => c.UserId == item.UserId)
                .SelectMany(c => c.CartItems)
                .FirstOrDefaultAsync(ci => ci.ProductId == item.ProductId);

            if (cartItem == null)
                return false;

            cartItem.Quantity = item.NewQuantity;
            await _context.SaveChangesAsync();
            return true;
        }
        

        public async Task<bool> ClearCartItemsAsync(int userId)
        {
            var cart = await _context.Carts.FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null)
                return false;

            await _context.CartItems
                          .Where(ci => ci.CartId == cart.CartId)
                          .ExecuteDeleteAsync();

            return true;
        }


    }
}
