using System;
using System.Collections.Generic;
using System.Text;

namespace StoreDataAccess.DTOs.ProductDTOs
{
    public class ProductSearchCardDTO
    {
        public int ProductId { get; set; }

        public string ProductName { get; set; } = null!;
    }
}
