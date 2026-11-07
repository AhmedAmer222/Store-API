using System;
using System.Collections.Generic;
using System.Text;

namespace StoreDataAccess.DTOs.ProductDTOs
{
    public class AddProductDTO
    {
        public string ProductName { get; set; } = null!;

        public string? Description { get; set; }

        public decimal Price { get; set; }

        public int Quantity { get; set; }

        public int CategoryId { get; set; }

        //public ICollection<ProductImageDTO> ProductImages { get; set; } = new List<ProductImageDTO>();
    }
}
