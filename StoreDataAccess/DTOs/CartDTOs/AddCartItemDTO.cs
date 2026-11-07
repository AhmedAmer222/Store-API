using System;
using System.Collections.Generic;
using System.Text;

namespace StoreDataAccess.DTOs.CartDTOs
{
    public class AddCartItemDTO
    {
        public int ProductId { get; set; }
        public int UserId { get; set; }
    }
}
