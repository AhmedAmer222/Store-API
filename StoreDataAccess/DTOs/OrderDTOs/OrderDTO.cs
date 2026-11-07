using StoreDataAccess.Models;


namespace StoreDataAccess.DTOs.OrderDTOs
{
    public class OrderDTO
    {
        public int OrderId { get; set; }
        public int UserId { get; set; }
        public DateTime OrderDate { get; set; }

        public decimal TotalPrice { get; set; }

        public string City { get; set; } = null!;

        public string Street { get; set; } = null!;

        public int TransactionId { get; set; }
        public decimal PaymentAmount { get; set; }
        public virtual ICollection<OrderItemDTO> OrderItems { get; set; } = new List<OrderItemDTO>();


    }
}
