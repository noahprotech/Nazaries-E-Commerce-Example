using Microsoft.EntityFrameworkCore;
using NazariesEcommerce.Core.Entities;
using NazariesEcommerce.Infrastructure.Data;
using NazariesEcommerce.Infrastructure.Services;

namespace NazariesEcommerce.API.Services;

public class OptimizedProductService : IProductService
{
    private readonly ApplicationDbContext _context;
    private readonly ICacheService _cacheService;
    private readonly ILogger<OptimizedProductService> _logger;

    public OptimizedProductService(
        ApplicationDbContext context,
        ICacheService cacheService,
        ILogger<OptimizedProductService> logger)
    {
        _context = context;
        _cacheService = cacheService;
        _logger = logger;
    }

    public async Task<IEnumerable<Product>> GetProductsAsync(int page = 1, int pageSize = 20, string? category = null, string? search = null)
    {
        var cacheKey = $"products_page_{page}_size_{pageSize}_cat_{category}_search_{search}";
        
        var cachedProducts = await _cacheService.GetAsync<IEnumerable<Product>>(cacheKey);
        if (cachedProducts != null)
        {
            return cachedProducts;
        }

        // Optimized query with proper indexing
        var query = _context.Products
            .AsNoTracking() // Disable change tracking for read-only operations
            .Include(p => p.Category)
            .Include(p => p.Supplier)
            .Include(p => p.Images.Where(img => img.IsPrimary))
            .Where(p => p.IsActive && !p.IsDeleted);

        // Apply filters efficiently
        if (!string.IsNullOrEmpty(category))
        {
            query = query.Where(p => p.Category.Name.ToLower().Contains(category.ToLower()));
        }

        if (!string.IsNullOrEmpty(search))
        {
            var searchLower = search.ToLower();
            query = query.Where(p => 
                p.Name.ToLower().Contains(searchLower) ||
                p.Description!.ToLower().Contains(searchLower) ||
                p.Brand!.ToLower().Contains(searchLower) ||
                p.SKU.ToLower().Contains(searchLower));
        }

        // Use efficient pagination
        var products = await query
            .OrderBy(p => p.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        await _cacheService.SetAsync(cacheKey, products, TimeSpan.FromMinutes(15));
        return products;
    }

    public async Task<Product?> GetProductByIdAsync(int id)
    {
        var cacheKey = $"product_{id}";
        
        var cachedProduct = await _cacheService.GetAsync<Product>(cacheKey);
        if (cachedProduct != null)
        {
            return cachedProduct;
        }

        // Optimized single product query
        var product = await _context.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.Supplier)
            .Include(p => p.Images)
            .Include(p => p.Reviews.Where(r => r.IsApproved))
            .Include(p => p.ProductTags)
            .FirstOrDefaultAsync(p => p.Id == id && p.IsActive && !p.IsDeleted);

        if (product != null)
        {
            await _cacheService.SetAsync(cacheKey, product, TimeSpan.FromMinutes(30));
        }

        return product;
    }

    public async Task<Product?> GetProductBySkuAsync(string sku)
    {
        var cacheKey = $"product_sku_{sku}";
        
        var cachedProduct = await _cacheService.GetAsync<Product>(cacheKey);
        if (cachedProduct != null)
        {
            return cachedProduct;
        }

        // Optimized SKU lookup with index
        var product = await _context.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.Supplier)
            .Include(p => p.Images.Where(img => img.IsPrimary))
            .FirstOrDefaultAsync(p => p.SKU == sku && p.IsActive && !p.IsDeleted);

        if (product != null)
        {
            await _cacheService.SetAsync(cacheKey, product, TimeSpan.FromMinutes(30));
        }

        return product;
    }

    public async Task<IEnumerable<Product>> GetFeaturedProductsAsync(int count = 8)
    {
        var cacheKey = $"featured_products_{count}";
        
        var cachedProducts = await _cacheService.GetAsync<IEnumerable<Product>>(cacheKey);
        if (cachedProducts != null)
        {
            return cachedProducts;
        }

        // Optimized featured products query
        var products = await _context.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.Images.Where(img => img.IsPrimary))
            .Where(p => p.IsFeatured && p.IsActive && !p.IsDeleted)
            .OrderByDescending(p => p.CreatedAt)
            .Take(count)
            .ToListAsync();

        await _cacheService.SetAsync(cacheKey, products, TimeSpan.FromMinutes(30));
        return products;
    }

    public async Task<IEnumerable<Product>> GetRelatedProductsAsync(int productId, int count = 4)
    {
        var cacheKey = $"related_products_{productId}_{count}";
        
        var cachedProducts = await _cacheService.GetAsync<IEnumerable<Product>>(cacheKey);
        if (cachedProducts != null)
        {
            return cachedProducts;
        }

        // Get product category first
        var product = await _context.Products
            .AsNoTracking()
            .Where(p => p.Id == productId)
            .Select(p => new { p.CategoryId })
            .FirstOrDefaultAsync();

        if (product == null)
        {
            return Enumerable.Empty<Product>();
        }

        // Optimized related products query
        var relatedProducts = await _context.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.Images.Where(img => img.IsPrimary))
            .Where(p => p.CategoryId == product.CategoryId && 
                       p.Id != productId && 
                       p.IsActive && !p.IsDeleted)
            .OrderByDescending(p => p.CreatedAt)
            .Take(count)
            .ToListAsync();

        await _cacheService.SetAsync(cacheKey, relatedProducts, TimeSpan.FromMinutes(15));
        return relatedProducts;
    }

    public async Task<IEnumerable<Category>> GetCategoriesAsync()
    {
        var cacheKey = "categories";
        
        var cachedCategories = await _cacheService.GetAsync<IEnumerable<Category>>(cacheKey);
        if (cachedCategories != null)
        {
            return cachedCategories;
        }

        // Optimized categories query with hierarchy
        var categories = await _context.Categories
            .AsNoTracking()
            .Include(c => c.SubCategories.Where(sc => !sc.IsDeleted))
            .Where(c => !c.IsDeleted)
            .OrderBy(c => c.Name)
            .ToListAsync();

        await _cacheService.SetAsync(cacheKey, categories, TimeSpan.FromHours(1));
        return categories;
    }

    public async Task<Product> CreateProductAsync(Product product)
    {
        _context.Products.Add(product);
        await _context.SaveChangesAsync();
        
        // Clear related caches efficiently
        await ClearProductCachesAsync();
        
        return product;
    }

    public async Task<Product> UpdateProductAsync(Product product)
    {
        _context.Products.Update(product);
        await _context.SaveChangesAsync();
        
        // Clear specific product caches
        await _cacheService.RemoveAsync($"product_{product.Id}");
        await _cacheService.RemoveAsync($"product_sku_{product.SKU}");
        await ClearProductCachesAsync();
        
        return product;
    }

    public async Task<bool> DeleteProductAsync(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product == null)
        {
            return false;
        }

        product.IsDeleted = true;
        product.IsActive = false;
        await _context.SaveChangesAsync();
        
        // Clear specific product caches
        await _cacheService.RemoveAsync($"product_{id}");
        await _cacheService.RemoveAsync($"product_sku_{product.SKU}");
        await ClearProductCachesAsync();
        
        return true;
    }

    public async Task<IEnumerable<Product>> SearchProductsAsync(string query, int page = 1, int pageSize = 20)
    {
        var cacheKey = $"search_{query}_page_{page}_size_{pageSize}";
        
        var cachedProducts = await _cacheService.GetAsync<IEnumerable<Product>>(cacheKey);
        if (cachedProducts != null)
        {
            return cachedProducts;
        }

        var queryLower = query.ToLower();
        
        // Optimized search with full-text search capabilities
        var products = await _context.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.Images.Where(img => img.IsPrimary))
            .Where(p => p.IsActive && !p.IsDeleted &&
                       (p.Name.ToLower().Contains(queryLower) ||
                        p.Description!.ToLower().Contains(queryLower) ||
                        p.Brand!.ToLower().Contains(queryLower) ||
                        p.SKU.ToLower().Contains(queryLower)))
            .OrderByDescending(p => p.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        await _cacheService.SetAsync(cacheKey, products, TimeSpan.FromMinutes(10));
        return products;
    }

    private async Task ClearProductCachesAsync()
    {
        // Clear pattern-based caches efficiently
        var patterns = new[]
        {
            "products_*",
            "featured_products_*",
            "related_products_*",
            "search_*",
            "categories"
        };

        foreach (var pattern in patterns)
        {
            await _cacheService.RemoveByPatternAsync(pattern);
        }
    }
}
