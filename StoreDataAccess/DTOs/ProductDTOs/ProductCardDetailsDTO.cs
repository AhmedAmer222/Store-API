using StoreDataAccess.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace StoreDataAccess.DTOs.ProductDTOs
{
    public class ProductCardDetailsDTO
    {
        public int ProductId { get; set; }

        public string ProductName { get; set; } = null!;

        public string? Description { get; set; }

        public decimal Price { get; set; }


        public string?  ImageUrl { get; set; } 
    }
}
