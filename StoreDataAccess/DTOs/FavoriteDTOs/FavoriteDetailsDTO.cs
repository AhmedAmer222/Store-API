using System;
using System.Collections.Generic;
using System.Text;

namespace StoreDataAccess.DTOs.FavoriteDTOs
{
    public class FavoriteDetailsDTO
    {
        public int FavoriteId { get; set; }
        public List<FavoriteItemDTO> favoriteItems { get; set; } = new List<FavoriteItemDTO>();
    }
}
