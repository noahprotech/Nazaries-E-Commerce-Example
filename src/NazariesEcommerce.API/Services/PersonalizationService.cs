using Microsoft.EntityFrameworkCore;
using NazariesEcommerce.Core.Entities;
using NazariesEcommerce.Infrastructure.Data;
using NazariesEcommerce.Infrastructure.Services;

namespace NazariesEcommerce.API.Services;

public class PersonalizationService : IPersonalizationService
{
    private readonly ApplicationDbContext _context;
    private readonly ICacheService _cacheService;
    private readonly ILogger<PersonalizationService> _logger;

    public PersonalizationService(
        ApplicationDbContext context,
        ICacheService cacheService,
        ILogger<PersonalizationService> logger)
    {
        _context = context;
        _cacheService = cacheService;
        _logger = logger;
    }

    public async Task<IEnumerable<Product>> GetPersonalizedProductsAsync(int userId, int count = 10)
    {
        var cacheKey = $"personalized_products_{userId}_{count}";
        
        var cachedProducts = await _cacheService.GetAsync<IEnumerable<Product>>(cacheKey);
        if (cachedProducts != null)
        {
            return cachedProducts;
        }

        // Get user preferences and purchase history
        var userPreferences = await GetUserPreferencesAsync(userId);
        var purchaseHistory = await GetUserPurchaseHistoryAsync(userId);
        var viewedProducts = await GetRecentlyViewedProductsAsync(userId, 20);

        var products = new List<Product>();

        // Algorithm 1: Based on purchase history
        if (purchaseHistory.Any())
        {
            var categoryIds = purchaseHistory.Select(p => p.CategoryId).Distinct();
            var brandPreferences = purchaseHistory.Select(p => p.Brand).Where(b => !string.IsNullOrEmpty(b)).Distinct();

            var categoryBasedProducts = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Images)
                .Where(p => categoryIds.Contains(p.CategoryId) && 
                           p.IsActive && !p.IsDeleted && 
                           !purchaseHistory.Select(ph => ph.Id).Contains(p.Id))
                .OrderByDescending(p => p.CreatedAt)
                .Take(count / 2)
                .ToListAsync();

            products.AddRange(categoryBasedProducts);

            if (brandPreferences.Any())
            {
                var brandBasedProducts = await _context.Products
                    .Include(p => p.Category)
                    .Include(p => p.Images)
                    .Where(p => brandPreferences.Contains(p.Brand) && 
                               p.IsActive && !p.IsDeleted && 
                               !products.Select(pr => pr.Id).Contains(p.Id))
                    .OrderByDescending(p => p.CreatedAt)
                    .Take(count / 4)
                    .ToListAsync();

                products.AddRange(brandBasedProducts);
            }
        }

        // Algorithm 2: Based on viewed products
        if (viewedProducts.Any())
        {
            var viewedCategoryIds = viewedProducts.Select(p => p.CategoryId).Distinct();
            var remainingCount = count - products.Count;

            if (remainingCount > 0)
            {
                var viewedBasedProducts = await _context.Products
                    .Include(p => p.Category)
                    .Include(p => p.Images)
                    .Where(p => viewedCategoryIds.Contains(p.CategoryId) && 
                               p.IsActive && !p.IsDeleted && 
                               !products.Select(pr => pr.Id).Contains(p.Id))
                    .OrderByDescending(p => p.CreatedAt)
                    .Take(remainingCount)
                    .ToListAsync();

                products.AddRange(viewedBasedProducts);
            }
        }

        // Algorithm 3: Fallback to trending products
        var finalCount = count - products.Count;
        if (finalCount > 0)
        {
            var trendingProducts = await GetTrendingProductsAsync(userId, finalCount);
            products.AddRange(trendingProducts);
        }

        var result = products.Take(count).ToList();
        await _cacheService.SetAsync(cacheKey, result, TimeSpan.FromMinutes(30));
        return result;
    }

    public async Task<IEnumerable<Product>> GetRecommendedProductsAsync(int userId, int productId, int count = 5)
    {
        var cacheKey = $"recommended_products_{userId}_{productId}_{count}";
        
        var cachedProducts = await _cacheService.GetAsync<IEnumerable<Product>>(cacheKey);
        if (cachedProducts != null)
        {
            return cachedProducts;
        }

        var product = await _context.Products
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == productId);

        if (product == null)
        {
            return Enumerable.Empty<Product>();
        }

        // Get products from the same category
        var categoryProducts = await _context.Products
            .Include(p => p.Category)
            .Include(p => p.Images)
            .Where(p => p.CategoryId == product.CategoryId && 
                       p.Id != productId && 
                       p.IsActive && !p.IsDeleted)
            .OrderByDescending(p => p.CreatedAt)
            .Take(count)
            .ToListAsync();

        await _cacheService.SetAsync(cacheKey, categoryProducts, TimeSpan.FromMinutes(15));
        return categoryProducts;
    }

    public async Task<IEnumerable<Product>> GetTrendingProductsAsync(int userId, int count = 8)
    {
        var cacheKey = $"trending_products_{userId}_{count}";
        
        var cachedProducts = await _cacheService.GetAsync<IEnumerable<Product>>(cacheKey);
        if (cachedProducts != null)
        {
            return cachedProducts;
        }

        // Get products with most orders in the last 30 days
        var thirtyDaysAgo = DateTime.UtcNow.AddDays(-30);
        
        var trendingProducts = await _context.Products
            .Include(p => p.Category)
            .Include(p => p.Images)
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

        await _cacheService.SetAsync(cacheKey, trendingProducts, TimeSpan.FromMinutes(20));
        return trendingProducts;
    }

    public async Task<IEnumerable<Product>> GetRecentlyViewedProductsAsync(int userId, int count = 5)
    {
        var cacheKey = $"recently_viewed_{userId}_{count}";
        
        var cachedProducts = await _cacheService.GetAsync<IEnumerable<Product>>(cacheKey);
        if (cachedProducts != null)
        {
            return cachedProducts;
        }

        // This is a simplified implementation
        // In production, you would have a separate table to track product views
        var recentOrders = await _context.Orders
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                    .ThenInclude(p => p.Images)
            .Where(o => o.UserId == userId && !o.IsDeleted)
            .OrderByDescending(o => o.CreatedAt)
            .Take(5)
            .ToListAsync();

        var products = recentOrders
            .SelectMany(o => o.OrderItems)
            .Select(oi => oi.Product)
            .Distinct()
            .Take(count)
            .ToList();

        await _cacheService.SetAsync(cacheKey, products, TimeSpan.FromMinutes(10));
        return products;
    }

    public async Task UpdateUserPreferencesAsync(int userId, string key, string value)
    {
        var preference = await _context.UserPreferences
            .FirstOrDefaultAsync(p => p.UserId == userId && p.Key == key);

        if (preference == null)
        {
            preference = new UserPreference
            {
                UserId = userId,
                Key = key,
                Value = value
            };
            _context.UserPreferences.Add(preference);
        }
        else
        {
            preference.Value = value;
            preference.UpdatedAt = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync();

        // Clear user's personalized cache
        await _cacheService.RemoveByPatternAsync($"personalized_products_{userId}_*");
        await _cacheService.RemoveByPatternAsync($"recommended_products_{userId}_*");
    }

    public async Task<Dictionary<string, string>> GetUserPreferencesAsync(int userId)
    {
        var cacheKey = $"user_preferences_{userId}";
        
        var cachedPreferences = await _cacheService.GetAsync<Dictionary<string, string>>(cacheKey);
        if (cachedPreferences != null)
        {
            return cachedPreferences;
        }

        var preferences = await _context.UserPreferences
            .Where(p => p.UserId == userId)
            .ToDictionaryAsync(p => p.Key, p => p.Value ?? string.Empty);

        await _cacheService.SetAsync(cacheKey, preferences, TimeSpan.FromMinutes(30));
        return preferences;
    }

    public async Task TrackProductViewAsync(int userId, int productId)
    {
        // In a real application, you would track this in a separate table
        // For now, we'll just update the cache
        await _cacheService.RemoveByPatternAsync($"recently_viewed_{userId}_*");
        await _cacheService.RemoveByPatternAsync($"personalized_products_{userId}_*");
    }

    public async Task TrackProductPurchaseAsync(int userId, int productId, int quantity)
    {
        // In a real application, you would track this in a separate table
        // For now, we'll just update the cache
        await _cacheService.RemoveByPatternAsync($"personalized_products_{userId}_*");
        await _cacheService.RemoveByPatternAsync($"trending_products_{userId}_*");
    }

    public async Task<IEnumerable<Product>> GetCampaignProductsAsync(string campaignId, int userId, int count = 10)
    {
        var cacheKey = $"campaign_products_{campaignId}_{userId}_{count}";
        
        var cachedProducts = await _cacheService.GetAsync<IEnumerable<Product>>(cacheKey);
        if (cachedProducts != null)
        {
            return cachedProducts;
        }

        // Campaign-specific product recommendations
        var products = new List<Product>();

        switch (campaignId.ToUpper())
        {
            case "SUMMER_SALE":
                products = await _context.Products
                    .Include(p => p.Category)
                    .Include(p => p.Images)
                    .Where(p => p.IsActive && !p.IsDeleted && 
                               (p.Category.Name.ToLower().Contains("summer") ||
                                p.Category.Name.ToLower().Contains("beach") ||
                                p.Category.Name.ToLower().Contains("outdoor")))
                    .OrderByDescending(p => p.CreatedAt)
                    .Take(count)
                    .ToListAsync();
                break;

            case "ELECTRONICS":
                products = await _context.Products
                    .Include(p => p.Category)
                    .Include(p => p.Images)
                    .Where(p => p.IsActive && !p.IsDeleted && 
                               p.Category.Name.ToLower().Contains("electronics"))
                    .OrderByDescending(p => p.CreatedAt)
                    .Take(count)
                    .ToListAsync();
                break;

            case "FASHION":
                products = await _context.Products
                    .Include(p => p.Category)
                    .Include(p => p.Images)
                    .Where(p => p.IsActive && !p.IsDeleted && 
                               (p.Category.Name.ToLower().Contains("clothing") ||
                                p.Category.Name.ToLower().Contains("fashion") ||
                                p.Category.Name.ToLower().Contains("apparel")))
                    .OrderByDescending(p => p.CreatedAt)
                    .Take(count)
                    .ToListAsync();
                break;

            default:
                // Fallback to personalized products
                products = (await GetPersonalizedProductsAsync(userId, count)).ToList();
                break;
        }

        await _cacheService.SetAsync(cacheKey, products, TimeSpan.FromMinutes(15));
        return products;
    }

    private async Task<IEnumerable<Product>> GetUserPurchaseHistoryAsync(int userId)
    {
        return await _context.Orders
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
            .Where(o => o.UserId == userId && !o.IsDeleted)
            .SelectMany(o => o.OrderItems)
            .Select(oi => oi.Product)
            .Distinct()
            .ToListAsync();
    }
}
