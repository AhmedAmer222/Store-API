using Microsoft.EntityFrameworkCore;
using StoreDataAccess.DTOs.ProductDTOs;
using StoreDataAccess.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace StoreDataAccess.Repositories.ProductReposetories
{
    public class ProductRepo : IProductRepo
    {
        private readonly StoreDbContext _context;

        public ProductRepo(StoreDbContext context)
        {
            _context = context;
        }

        public async Task<ProductDetailsDTO?> GetProductAsync(int id)
        {
            return await _context.Products
            .AsNoTracking()
            .Where(p => p.ProductId == id)
            .Select(p => new ProductDetailsDTO
            {
                ProductId = p.ProductId,
                ProductName = p.ProductName,
                Description = p.Description,
                Price = p.Price,
                Quantity = p.Quantity,
                CategoryId = p.CategoryId,
                CategoryName = p.Category.CategoryName,

                ProductImages = p.ProductImages.Select(pi => new ProductImageDTO
                {
                    ImageId = pi.ImageId,
                    ImageUrl = pi.ImageUrl,
                    ImageOrder = pi.ImageOrder,
                    IsMain = pi.IsMain
                }).ToList()
            }).FirstOrDefaultAsync();
        }

        public async Task<bool> IsProductExistAsync(int productId)
        {
            var IsProductExist = await _context.Products.AnyAsync(p => p.ProductId == productId);

            return IsProductExist;
        }
        
        
        
        public async Task<List<ProductCardDetailsDTO>> GetAllProductsForCategoryAsync(int categoryId, int pageNumber, int pageSize)
        {
            var products = await _context.Products
                .AsNoTracking()
                .Where(p => p.CategoryId == categoryId)
                .OrderBy(p => p.ProductName ?? "")
                .ThenBy(p => p.ProductId)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(p => new ProductCardDetailsDTO
                {
                    ProductId = p.ProductId,
                    ProductName = p.ProductName,
                    Description = p.Description,
                    Price = p.Price,
                }) .ToListAsync();
        
            return products;
        }

        public async Task<List<ProductCardDetailsDTO>> GetAllProductsForDashboardAsync(int PageNumber, int PageSize)
        {
            var products = await _context.Products
                    .AsNoTracking()
                    .OrderByDescending(p => p.TotalSold)
                    .ThenBy(p => p.ProductId)
                    .Skip((PageNumber - 1) * PageSize)
                    .Take(PageSize)
                    .Select(p => new ProductCardDetailsDTO
                    {
                        ProductId = p.ProductId,
                        ProductName = p.ProductName,
                        Description = p.Description,
                        Price = p.Price,
                    }).ToListAsync();

            return products;
        }

        public async Task<List<ProductCardDetailsDTO>> GetProductsByCategoryForHomeSliderAsync(int categoryId, int SliderSize)
        {
            var products = await _context.Products
                    .AsNoTracking()
                    .Where(p => p.CategoryId == categoryId)
                    .OrderByDescending(p => p.TotalSold)
                    .ThenBy(p => p.ProductId)
                    .Take(SliderSize)
                    .Select(p => new ProductCardDetailsDTO
                    {
                        ProductId = p.ProductId,
                        ProductName = p.ProductName,
                        Description = p.Description,
                        Price = p.Price,
                    }).ToListAsync();

            return products;
        }

        
        public async Task<List<ProductSearchCardDTO>> SearchForProductsAsync(string name)
        {
            var products = await _context.Products
                    .AsNoTracking()
                    .Where(p => p.ProductName.Contains(name))
                    .OrderBy(p => p.ProductName)
                    .Select(p => new ProductSearchCardDTO
                    {
                        ProductId = p.ProductId,
                        ProductName = p.ProductName,
                    }).ToListAsync();

            return products;
        }

        
        public async Task<int> AddProductAsync(AddProductDTO newProduct)
        {
            var product = new Product
            {
                ProductName = newProduct.ProductName,
                Description = newProduct.Description,
                Price = newProduct.Price,
                Quantity = newProduct.Quantity,
                CategoryId = newProduct.CategoryId,
                CreatedAt = DateTime.UtcNow,
                //ProductImages = newProduct.ProductImages.Select(pi => new ProductImage
                //{
                //    ImageUrl = pi.ImageUrl,
                //    ImageOrder = pi.ImageOrder,
                //    IsMain = pi.IsMain
                //}).ToList()
            };

            await _context.Products.AddAsync(product);

            int RowsAffected = await _context.SaveChangesAsync();

            if (RowsAffected > 0)
            {
                return product.ProductId;
            }

            return 0;
        }
        
        public async Task<bool> UpdateProductAsync(int id, UpdateProductDTO updatedProduct)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
                return false;

            product.ProductName = updatedProduct.ProductName;
            product.Description = updatedProduct.Description;
            product.Price = updatedProduct.Price;
            product.Quantity = updatedProduct.Quantity;
            product.CategoryId = updatedProduct.CategoryId;
            product.CreatedAt = updatedProduct.CreatedAt;

            int RowsAffected = await _context.SaveChangesAsync();

            if (RowsAffected <= 0)
                return false;

            return true;
        }

       
        public async Task<bool> DeleteProductAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);
            
            if (product == null)
                return false;

            _context.Products.Remove(product);
            
            int RowsAffected = await _context.SaveChangesAsync();

            if (RowsAffected <= 0)
                return false;

            return true;
        }



    }
}
