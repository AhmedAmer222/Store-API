using System;
using System.Collections.Generic;
using System.Text;

namespace StoreDataAccess.DTOs.CartDTOs
{
    public class CartDetailsDTO
    {
        public int CartId { get; set; }

        public List<CartItemDTO> CartItems { get; set; } = new List<CartItemDTO>();
    }
}
