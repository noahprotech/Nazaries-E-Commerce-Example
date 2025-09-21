using NazariesEcommerce.Core.Entities;

namespace NazariesEcommerce.API.Services;

public interface IOrderService
{
    Task<IEnumerable<Order>> GetOrdersAsync(int userId, int page = 1, int pageSize = 20);
    Task<Order?> GetOrderByIdAsync(int id);
    Task<Order?> GetOrderByNumberAsync(string orderNumber);
    Task<Order> CreateOrderAsync(Order order);
    Task<Order> UpdateOrderStatusAsync(int orderId, OrderStatus status);
    Task<bool> CancelOrderAsync(int orderId);
    Task<IEnumerable<Order>> GetOrdersByStatusAsync(OrderStatus status, int page = 1, int pageSize = 20);
    Task<decimal> CalculateOrderTotalAsync(IEnumerable<OrderItem> orderItems, string? couponCode = null);
}
