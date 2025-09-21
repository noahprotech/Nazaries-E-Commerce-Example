using Microsoft.EntityFrameworkCore;
using NazariesEcommerce.Core.Entities;
using NazariesEcommerce.Infrastructure.Data;

namespace NazariesEcommerce.Blazor.Services;

public class DashboardService : IDashboardService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<DashboardService> _logger;

    public DashboardService(ApplicationDbContext context, ILogger<DashboardService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<DashboardData> GetDashboardDataAsync()
    {
        try
        {
            var now = DateTime.UtcNow;
            var startOfMonth = new DateTime(now.Year, now.Month, 1);
            var startOfLastMonth = startOfMonth.AddMonths(-1);

            var totalRevenue = await _context.Orders
                .Where(o => !o.IsDeleted)
                .SumAsync(o => o.TotalAmount);

            var totalOrders = await _context.Orders
                .CountAsync(o => !o.IsDeleted);

            var totalProducts = await _context.Products
                .CountAsync(p => p.IsActive && !p.IsDeleted);

            var activeCustomers = await _context.Users
                .CountAsync(u => u.Role == UserRole.Customer && !u.IsDeleted);

            var monthlyRevenue = await _context.Orders
                .Where(o => !o.IsDeleted && o.CreatedAt >= startOfMonth)
                .SumAsync(o => o.TotalAmount);

            var monthlyOrders = await _context.Orders
                .CountAsync(o => !o.IsDeleted && o.CreatedAt >= startOfMonth);

            var pendingOrders = await _context.Orders
                .CountAsync(o => !o.IsDeleted && o.Status == OrderStatus.Pending);

            var lowStockProducts = await _context.Products
                .CountAsync(p => p.IsActive && !p.IsDeleted && p.StockQuantity <= (p.MinStockLevel ?? 10));

            return new DashboardData
            {
                TotalRevenue = totalRevenue,
                TotalOrders = totalOrders,
                TotalProducts = totalProducts,
                ActiveCustomers = activeCustomers,
                MonthlyRevenue = monthlyRevenue,
                MonthlyOrders = monthlyOrders,
                PendingOrders = pendingOrders,
                LowStockProducts = lowStockProducts
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving dashboard data");
            return new DashboardData();
        }
    }

    public async Task<List<Order>> GetRecentOrdersAsync(int count)
    {
        try
        {
            return await _context.Orders
                .Include(o => o.User)
                .Include(o => o.OrderItems)
                .Where(o => !o.IsDeleted)
                .OrderByDescending(o => o.CreatedAt)
                .Take(count)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving recent orders");
            return new List<Order>();
        }
    }

    public async Task<List<Product>> GetTopProductsAsync(int count)
    {
        try
        {
            var thirtyDaysAgo = DateTime.UtcNow.AddDays(-30);
            
            return await _context.Products
                .Include(p => p.Category)
                .Where(p => p.IsActive && !p.IsDeleted)
                .Select(p => new
                {
                    Product = p,
                    OrderCount = p.OrderItems
                        .Where(oi => oi.Order.CreatedAt >= thirtyDaysAgo)
                        .Sum(oi => oi.Quantity)
                })
                .OrderByDescending(x => x.OrderCount)
                .ThenByDescending(x => x.Product.CreatedAt)
                .Take(count)
                .Select(x => x.Product)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving top products");
            return new List<Product>();
        }
    }

    public async Task<List<Order>> GetOrdersByStatusAsync(OrderStatus status, int count)
    {
        try
        {
            return await _context.Orders
                .Include(o => o.User)
                .Include(o => o.OrderItems)
                .Where(o => !o.IsDeleted && o.Status == status)
                .OrderByDescending(o => o.CreatedAt)
                .Take(count)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving orders by status");
            return new List<Order>();
        }
    }

    public async Task<decimal> GetRevenueByPeriodAsync(DateTime startDate, DateTime endDate)
    {
        try
        {
            return await _context.Orders
                .Where(o => !o.IsDeleted && o.CreatedAt >= startDate && o.CreatedAt <= endDate)
                .SumAsync(o => o.TotalAmount);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving revenue by period");
            return 0;
        }
    }
}
