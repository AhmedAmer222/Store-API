namespace StoreDataAccess.DTOs.OrderDTOs
{
    public class AddOrderDTO
    {
        public int UserId { get; set; }
        public string City { get; set; } = null!;
        public string Street { get; set; } = null!;
    }
}
