using Microsoft.EntityFrameworkCore;
using NazariesEcommerce.Core.Entities;
using NazariesEcommerce.Infrastructure.Data;
using NazariesEcommerce.Infrastructure.Services;

namespace NazariesEcommerce.API.Services;

public class OrderService : IOrderService
{
    private readonly ApplicationDbContext _context;
    private readonly ICacheService _cacheService;
    private readonly ILogger<OrderService> _logger;

    public OrderService(
        ApplicationDbContext context,
        ICacheService cacheService,
        ILogger<OrderService> logger)
    {
        _context = context;
        _cacheService = cacheService;
        _logger = logger;
    }

    public async Task<IEnumerable<Order>> GetOrdersAsync(int userId, int page = 1, int pageSize = 20)
    {
        var cacheKey = $"orders_user_{userId}_page_{page}_size_{pageSize}";
        
        var cachedOrders = await _cacheService.GetAsync<IEnumerable<Order>>(cacheKey);
        if (cachedOrders != null)
        {
            return cachedOrders;
        }

        var orders = await _context.Orders
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
            .Include(o => o.ShippingAddress)
            .Include(o => o.BillingAddress)
            .Include(o => o.Payments)
            .Where(o => o.UserId == userId && !o.IsDeleted)
            .OrderByDescending(o => o.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        await _cacheService.SetAsync(cacheKey, orders, TimeSpan.FromMinutes(10));
        return orders;
    }

    public async Task<Order?> GetOrderByIdAsync(int id)
    {
        var cacheKey = $"order_{id}";
        
        var cachedOrder = await _cacheService.GetAsync<Order>(cacheKey);
        if (cachedOrder != null)
        {
            return cachedOrder;
        }

        var order = await _context.Orders
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
            .Include(o => o.ShippingAddress)
            .Include(o => o.BillingAddress)
            .Include(o => o.Payments)
            .Include(o => o.User)
            .FirstOrDefaultAsync(o => o.Id == id && !o.IsDeleted);

        if (order != null)
        {
            await _cacheService.SetAsync(cacheKey, order, TimeSpan.FromMinutes(15));
        }

        return order;
    }

    public async Task<Order?> GetOrderByNumberAsync(string orderNumber)
    {
        var cacheKey = $"order_number_{orderNumber}";
        
        var cachedOrder = await _cacheService.GetAsync<Order>(cacheKey);
        if (cachedOrder != null)
        {
            return cachedOrder;
        }

        var order = await _context.Orders
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
            .Include(o => o.ShippingAddress)
            .Include(o => o.BillingAddress)
            .Include(o => o.Payments)
            .Include(o => o.User)
            .FirstOrDefaultAsync(o => o.OrderNumber == orderNumber && !o.IsDeleted);

        if (order != null)
        {
            await _cacheService.SetAsync(cacheKey, order, TimeSpan.FromMinutes(15));
        }

        return order;
    }

    public async Task<Order> CreateOrderAsync(Order order)
    {
        // Generate unique order number
        order.OrderNumber = await GenerateOrderNumberAsync();
        
        // Calculate totals
        order.SubTotal = order.OrderItems.Sum(oi => oi.TotalPrice);
        order.TaxAmount = order.SubTotal * 0.08m; // 8% tax rate
        order.ShippingAmount = CalculateShippingAmount(order.SubTotal);
        order.TotalAmount = order.SubTotal + order.TaxAmount + order.ShippingAmount;

        // Apply discount if coupon code provided
        if (!string.IsNullOrEmpty(order.CouponCode))
        {
            var discount = await CalculateDiscountAsync(order.CouponCode, order.SubTotal);
            order.DiscountAmount = discount;
            order.TotalAmount -= discount;
        }

        // Update product stock
        await UpdateProductStockAsync(order.OrderItems);

        _context.Orders.Add(order);
        await _context.SaveChangesAsync();

        // Clear user's order cache
        await _cacheService.RemoveByPatternAsync($"orders_user_{order.UserId}_*");

        return order;
    }

    public async Task<Order> UpdateOrderStatusAsync(int orderId, OrderStatus status)
    {
        var order = await _context.Orders.FindAsync(orderId);
        if (order == null)
        {
            throw new ArgumentException("Order not found");
        }

        order.Status = status;
        order.UpdatedAt = DateTime.UtcNow;

        // Update timestamps based on status
        switch (status)
        {
            case OrderStatus.Shipped:
                order.ShippedAt = DateTime.UtcNow;
                break;
            case OrderStatus.Delivered:
                order.DeliveredAt = DateTime.UtcNow;
                break;
        }

        await _context.SaveChangesAsync();

        // Clear related caches
        await _cacheService.RemoveAsync($"order_{orderId}");
        await _cacheService.RemoveAsync($"order_number_{order.OrderNumber}");
        await _cacheService.RemoveByPatternAsync($"orders_user_{order.UserId}_*");

        return order;
    }

    public async Task<bool> CancelOrderAsync(int orderId)
    {
        var order = await _context.Orders.FindAsync(orderId);
        if (order == null)
        {
            return false;
        }

        // Only allow cancellation for pending or confirmed orders
        if (order.Status != OrderStatus.Pending && order.Status != OrderStatus.Confirmed)
        {
            return false;
        }

        order.Status = OrderStatus.Cancelled;
        order.UpdatedAt = DateTime.UtcNow;

        // Restore product stock
        await RestoreProductStockAsync(order.OrderItems);

        await _context.SaveChangesAsync();

        // Clear related caches
        await _cacheService.RemoveAsync($"order_{orderId}");
        await _cacheService.RemoveAsync($"order_number_{order.OrderNumber}");
        await _cacheService.RemoveByPatternAsync($"orders_user_{order.UserId}_*");

        return true;
    }

    public async Task<IEnumerable<Order>> GetOrdersByStatusAsync(OrderStatus status, int page = 1, int pageSize = 20)
    {
        var cacheKey = $"orders_status_{status}_page_{page}_size_{pageSize}";
        
        var cachedOrders = await _cacheService.GetAsync<IEnumerable<Order>>(cacheKey);
        if (cachedOrders != null)
        {
            return cachedOrders;
        }

        var orders = await _context.Orders
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
            .Include(o => o.User)
            .Where(o => o.Status == status && !o.IsDeleted)
            .OrderByDescending(o => o.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        await _cacheService.SetAsync(cacheKey, orders, TimeSpan.FromMinutes(5));
        return orders;
    }

    public async Task<decimal> CalculateOrderTotalAsync(IEnumerable<OrderItem> orderItems, string? couponCode = null)
    {
        var subtotal = orderItems.Sum(oi => oi.TotalPrice);
        var taxAmount = subtotal * 0.08m; // 8% tax rate
        var shippingAmount = CalculateShippingAmount(subtotal);
        var total = subtotal + taxAmount + shippingAmount;

        if (!string.IsNullOrEmpty(couponCode))
        {
            var discount = await CalculateDiscountAsync(couponCode, subtotal);
            total -= discount;
        }

        return total;
    }

    private async Task<string> GenerateOrderNumberAsync()
    {
        var prefix = "NAZ";
        var timestamp = DateTime.UtcNow.ToString("yyyyMMddHHmmss");
        var random = new Random().Next(1000, 9999);
        return $"{prefix}{timestamp}{random}";
    }

    private decimal CalculateShippingAmount(decimal subtotal)
    {
        // Free shipping for orders over $100
        if (subtotal >= 100)
        {
            return 0;
        }

        // Standard shipping rates
        if (subtotal >= 50)
        {
            return 5.99m;
        }

        return 9.99m;
    }

    private async Task<decimal> CalculateDiscountAsync(string couponCode, decimal subtotal)
    {
        // This is a simplified implementation
        // In production, you would have a proper coupon/discount system
        var discount = 0m;
        
        switch (couponCode.ToUpper())
        {
            case "WELCOME10":
                discount = subtotal * 0.10m; // 10% off
                break;
            case "SAVE20":
                discount = subtotal * 0.20m; // 20% off
                break;
            case "FREESHIP":
                discount = 9.99m; // Free shipping
                break;
        }

        return Math.Min(discount, subtotal); // Don't allow negative totals
    }

    private async Task UpdateProductStockAsync(IEnumerable<OrderItem> orderItems)
    {
        foreach (var item in orderItems)
        {
            var product = await _context.Products.FindAsync(item.ProductId);
            if (product != null)
            {
                product.StockQuantity -= item.Quantity;
                if (product.StockQuantity < 0)
                {
                    product.StockQuantity = 0;
                }
            }
        }
    }

    private async Task RestoreProductStockAsync(IEnumerable<OrderItem> orderItems)
    {
        foreach (var item in orderItems)
        {
            var product = await _context.Products.FindAsync(item.ProductId);
            if (product != null)
            {
                product.StockQuantity += item.Quantity;
            }
        }
    }
}
