using StoreDataAccess.DTOs.OrderDTOs;
using StoreDataAccess.Repositories.OrderReposotories;

namespace StoreBusiness.OrderServicies
{
    public class OrderService : IOrderSevice
    {
        private readonly IOrderRepo _orderRepo;
        
        public OrderService(IOrderRepo orderRepo)
        {
            _orderRepo = orderRepo;
        }

        public async Task<int> CreateOrderAsync(AddOrderDTO order)
        {
            return await _orderRepo.CreateOrderAsync(order);
        }

        public async Task<List<OrderDTO>> GetOrdersForUserAsync(int userId)
        {
            return await _orderRepo.GetOrdersForUserAsync(userId);
        }

        public async Task<OrderDTO> GetOrderDetailsAsync(int orderId)
        {
            return await _orderRepo.GetOrderByIdAsync(orderId);
        }

        public async Task<List<OrderDTO>> GetTopOrdersAsync(int ordersNumber)
        {
            return await _orderRepo.GetTopOrdersAsync(ordersNumber);
        }
    }
}
