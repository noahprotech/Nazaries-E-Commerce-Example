using NazariesEcommerce.Core.Entities;

namespace NazariesEcommerce.Blazor.Services;

public interface IDashboardService
{
    Task<DashboardData> GetDashboardDataAsync();
    Task<List<Order>> GetRecentOrdersAsync(int count);
    Task<List<Product>> GetTopProductsAsync(int count);
    Task<List<Order>> GetOrdersByStatusAsync(OrderStatus status, int count);
    Task<decimal> GetRevenueByPeriodAsync(DateTime startDate, DateTime endDate);
}

public class DashboardData
{
    public decimal TotalRevenue { get; set; }
    public int TotalOrders { get; set; }
    public int TotalProducts { get; set; }
    public int ActiveCustomers { get; set; }
    public decimal MonthlyRevenue { get; set; }
    public int MonthlyOrders { get; set; }
    public int PendingOrders { get; set; }
    public int LowStockProducts { get; set; }
}
