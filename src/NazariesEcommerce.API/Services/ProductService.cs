using Microsoft.EntityFrameworkCore;
using NazariesEcommerce.Core.Entities;
using NazariesEcommerce.Infrastructure.Data;
using NazariesEcommerce.Infrastructure.Services;

namespace NazariesEcommerce.API.Services;

public class ProductService : IProductService
{
    private readonly ApplicationDbContext _context;
    private readonly ICacheService _cacheService;
    private readonly ILogger<ProductService> _logger;

    public ProductService(
        ApplicationDbContext context,
        ICacheService cacheService,
        ILogger<ProductService> logger)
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

        var query = _context.Products
            .Include(p => p.Category)
            .Include(p => p.Supplier)
            .Include(p => p.Images)
            .Where(p => p.IsActive && !p.IsDeleted);

        if (!string.IsNullOrEmpty(category))
        {
            query = query.Where(p => p.Category.Name.ToLower().Contains(category.ToLower()));
        }

        if (!string.IsNullOrEmpty(search))
        {
            query = query.Where(p => p.Name.ToLower().Contains(search.ToLower()) ||
                                   p.Description!.ToLower().Contains(search.ToLower()) ||
                                   p.Brand!.ToLower().Contains(search.ToLower()));
        }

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

        var product = await _context.Products
            .Include(p => p.Category)
            .Include(p => p.Supplier)
            .Include(p => p.Images)
            .Include(p => p.Reviews)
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

        var product = await _context.Products
            .Include(p => p.Category)
            .Include(p => p.Supplier)
            .Include(p => p.Images)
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

        var products = await _context.Products
            .Include(p => p.Category)
            .Include(p => p.Images)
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

        var product = await _context.Products
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == productId);

        if (product == null)
        {
            return Enumerable.Empty<Product>();
        }

        var relatedProducts = await _context.Products
            .Include(p => p.Category)
            .Include(p => p.Images)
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

        var categories = await _context.Categories
            .Include(c => c.SubCategories)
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
        
        // Clear related caches
        await _cacheService.RemoveByPatternAsync("products_*");
        await _cacheService.RemoveByPatternAsync("featured_products_*");
        await _cacheService.RemoveByPatternAsync("categories");
        
        return product;
    }

    public async Task<Product> UpdateProductAsync(Product product)
    {
        _context.Products.Update(product);
        await _context.SaveChangesAsync();
        
        // Clear related caches
        await _cacheService.RemoveAsync($"product_{product.Id}");
        await _cacheService.RemoveAsync($"product_sku_{product.SKU}");
        await _cacheService.RemoveByPatternAsync("products_*");
        await _cacheService.RemoveByPatternAsync("featured_products_*");
        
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
        
        // Clear related caches
        await _cacheService.RemoveAsync($"product_{id}");
        await _cacheService.RemoveAsync($"product_sku_{product.SKU}");
        await _cacheService.RemoveByPatternAsync("products_*");
        await _cacheService.RemoveByPatternAsync("featured_products_*");
        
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

        var products = await _context.Products
            .Include(p => p.Category)
            .Include(p => p.Images)
            .Where(p => p.IsActive && !p.IsDeleted &&
                       (p.Name.ToLower().Contains(query.ToLower()) ||
                        p.Description!.ToLower().Contains(query.ToLower()) ||
                        p.Brand!.ToLower().Contains(query.ToLower()) ||
                        p.SKU.ToLower().Contains(query.ToLower())))
            .OrderByDescending(p => p.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        await _cacheService.SetAsync(cacheKey, products, TimeSpan.FromMinutes(10));
        return products;
    }
}
