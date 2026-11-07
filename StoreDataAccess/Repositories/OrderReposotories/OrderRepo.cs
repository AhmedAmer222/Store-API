using Microsoft.EntityFrameworkCore;
using StoreDataAccess.DTOs.OrderDTOs;
using StoreDataAccess.Models;
using StoreDataAccess.Repositories.CartRepositories;

namespace StoreDataAccess.Repositories.OrderReposotories
{
    public class OrderRepo : IOrderRepo
    {
        private readonly StoreDbContext _context;
        private readonly ICartRepo _cartRepo;

        public OrderRepo(StoreDbContext context, ICartRepo cartRepo)
        {
            _context = context;
            _cartRepo = cartRepo;
        }


        public async Task<int> CreateOrderAsync(AddOrderDTO order)
        {
            var cart = await _context.CartItems
                            .AsNoTracking()
                            .Where(ci => ci.Cart.UserId == order.UserId)
                            .Select(item => new
                            {
                                item.ProductId,
                                item.Quantity,
                                Price = item.Product.Price

                            })
                            .ToListAsync();

            if (cart.Count == 0)
                return 0;

            decimal totalPrice = 0;
            foreach (var item in cart)
            {
                totalPrice += (item.Quantity * item.Price);
            }

            var NewOrder = new Order
            {
                UserId = order.UserId,
                OrderDate = DateTime.UtcNow,
                TotalPrice = totalPrice,
                City = order.City,
                Street = order.Street,
                CreatedAt = DateTime.UtcNow,

                OrderItems = cart.Select(c => new OrderItem
                {
                    ProductId = c.ProductId,
                    Quantity = c.Quantity,
                    UnitPrice = c.Price
                }).ToList(),

               Transaction = new Transaction
               {
                   UserId = order.UserId,
                   PaymentAmount = totalPrice,
                   Timestamp = DateTime.UtcNow
               }
            };

            

            await using var transaction =
                 await _context.Database.BeginTransactionAsync();
            try
            {
                await _context.AddAsync(NewOrder);
                await _context.SaveChangesAsync();
                // here is the part of thrasaction
                await _cartRepo.ClearCartItemsAsync(order.UserId);

                await transaction.CommitAsync();

                return NewOrder.OrderId;
            }
            catch
            {
                await transaction.RollbackAsync();
                return 0;
            }

        }


        public async Task<List<OrderDTO>> GetOrdersForUserAsync(int userId)
        {
            var orders = await _context.Orders
                               .AsNoTracking()
                               .Where(o => o.UserId == userId)
                               .Select(o => new OrderDTO
                               {
                                   OrderId = o.OrderId,
                                   UserId = o.UserId,
                                   OrderDate = o.OrderDate,
                                   TotalPrice = o.TotalPrice,
                                   City = o.City,
                                   Street = o.Street,
                                   TransactionId = o.Transaction.TransactionId,
                                   PaymentAmount = o.Transaction.PaymentAmount,

                                   OrderItems = o.OrderItems.Select(item => new OrderItemDTO
                                   {
                                       OrderItemId = item.OrderItemId,
                                       ProductId = item.ProductId,
                                       Quantity = item.Quantity,
                                       UnitPrice = item.UnitPrice
                                   }).ToList()
                               })
                               .ToListAsync();

            return orders;
        }



        public async Task<OrderDTO?> GetOrderByIdAsync(int orderId)
        {
            var order = await _context.Orders
                               .AsNoTracking()
                               .Where(o => o.OrderId == orderId)
                               .Select(o => new OrderDTO
                               {
                                   OrderId = o.OrderId,
                                   UserId = o.UserId,
                                   OrderDate = o.OrderDate,
                                   TotalPrice = o.TotalPrice,
                                   City = o.City,
                                   Street = o.Street,
                                   TransactionId = o.Transaction.TransactionId,
                                   PaymentAmount = o.Transaction.PaymentAmount,

                                   OrderItems = o.OrderItems.Select(item => new OrderItemDTO
                                   {
                                       OrderItemId = item.OrderItemId,
                                       ProductId = item.ProductId,
                                       Quantity = item.Quantity,
                                       UnitPrice = item.UnitPrice
                                   }).ToList()
                               })
                               .FirstOrDefaultAsync();

            if (order == null)
                return null;

            return order;
        }


        public async Task<List<OrderDTO>> GetTopOrdersAsync(int ordersNumber)
        {
            var orders = await _context.Orders
                               .AsNoTracking()
                               .OrderByDescending(o => o.TotalPrice)
                               .Take(ordersNumber)
                               .Select(o => new OrderDTO
                               {
                                   OrderId = o.OrderId,
                                   UserId = o.UserId,
                                   OrderDate = o.OrderDate,
                                   TotalPrice = o.TotalPrice,
                                   City = o.City,
                                   Street = o.Street,
                                   TransactionId = o.Transaction.TransactionId,
                                   PaymentAmount = o.Transaction.PaymentAmount,

                                   OrderItems = o.OrderItems.Select(item => new OrderItemDTO
                                   {
                                       OrderItemId = item.OrderItemId,
                                       ProductId = item.ProductId,
                                       Quantity = item.Quantity,
                                       UnitPrice = item.UnitPrice
                                   }).ToList()
                               })
                               .ToListAsync();

            return orders;
        }


    }
}
