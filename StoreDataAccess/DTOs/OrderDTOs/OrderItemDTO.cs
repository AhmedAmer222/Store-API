using System;
using System.Collections.Generic;
using System.Text;

namespace StoreDataAccess.DTOs.OrderDTOs
{
    public class OrderItemDTO
    {
        public int OrderItemId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}
