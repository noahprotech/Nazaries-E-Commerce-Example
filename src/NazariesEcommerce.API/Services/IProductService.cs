using NazariesEcommerce.Core.Entities;

namespace NazariesEcommerce.API.Services;

public interface IProductService
{
    Task<IEnumerable<Product>> GetProductsAsync(int page = 1, int pageSize = 20, string? category = null, string? search = null);
    Task<Product?> GetProductByIdAsync(int id);
    Task<Product?> GetProductBySkuAsync(string sku);
    Task<IEnumerable<Product>> GetFeaturedProductsAsync(int count = 8);
    Task<IEnumerable<Product>> GetRelatedProductsAsync(int productId, int count = 4);
    Task<IEnumerable<Category>> GetCategoriesAsync();
    Task<Product> CreateProductAsync(Product product);
    Task<Product> UpdateProductAsync(Product product);
    Task<bool> DeleteProductAsync(int id);
    Task<IEnumerable<Product>> SearchProductsAsync(string query, int page = 1, int pageSize = 20);
}
