using System;
using System.Collections.Generic;
using System.Text;

namespace StoreDataAccess.DTOs.CartDTOs
{
    public class UpdateCartItemDTO
    {
        public int UserId { get; set; }
        public int ProductId { get; set; }
        public int NewQuantity { get; set; }
    }
}
