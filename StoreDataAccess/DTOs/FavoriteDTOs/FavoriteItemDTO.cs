using System;
using System.Collections.Generic;
using System.Text;

namespace StoreDataAccess.DTOs.FavoriteDTOs
{
    public class FavoriteItemDTO
    {
        public int ProductId { get; set; }

        public string ProductName { get; set; } = null!;

        public decimal Price { get; set; }

        public string? Description { get; set; }
    }
}
