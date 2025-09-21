using NazariesEcommerce.Core.Entities;

namespace NazariesEcommerce.API.Services;

public interface IPersonalizationService
{
    Task<IEnumerable<Product>> GetPersonalizedProductsAsync(int userId, int count = 10);
    Task<IEnumerable<Product>> GetRecommendedProductsAsync(int userId, int productId, int count = 5);
    Task<IEnumerable<Product>> GetTrendingProductsAsync(int userId, int count = 8);
    Task<IEnumerable<Product>> GetRecentlyViewedProductsAsync(int userId, int count = 5);
    Task UpdateUserPreferencesAsync(int userId, string key, string value);
    Task<Dictionary<string, string>> GetUserPreferencesAsync(int userId);
    Task TrackProductViewAsync(int userId, int productId);
    Task TrackProductPurchaseAsync(int userId, int productId, int quantity);
    Task<IEnumerable<Product>> GetCampaignProductsAsync(string campaignId, int userId, int count = 10);
}
