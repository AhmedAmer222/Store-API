using StoreDataAccess.DTOs.OrderDTOs;

namespace StoreDataAccess.Repositories.OrderReposotories
{
    public interface IOrderRepo
    {
        public Task<int> CreateOrderAsync(AddOrderDTO order);

        public Task<List<OrderDTO>> GetOrdersForUserAsync(int userId);

        public Task<OrderDTO> GetOrderByIdAsync(int orderId);

        public Task<List<OrderDTO>> GetTopOrdersAsync(int ordersNumber);
    }
}
