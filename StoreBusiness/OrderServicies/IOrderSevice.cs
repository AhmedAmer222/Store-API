using StoreDataAccess.DTOs.OrderDTOs;

namespace StoreBusiness.OrderServicies
{
    public interface IOrderSevice
    {
        public Task<int> CreateOrderAsync(AddOrderDTO order);

        public Task<List<OrderDTO>> GetOrdersForUserAsync(int userId);

        public Task<OrderDTO> GetOrderDetailsAsync(int orderId);

        public Task<List<OrderDTO>> GetTopOrdersAsync(int ordersNumber);
    }
}
