using System;
using System.Collections.Generic;
using System.Text;

namespace StoreDataAccess.DTOs.ProductDTOs
{
    public class ProductImageDTO
    {
        public int ImageId { get; set; }
        public string ImageUrl { get; set; } = null!;
        public int ImageOrder { get; set; }
        public bool IsMain { get; set; }
    }
}
