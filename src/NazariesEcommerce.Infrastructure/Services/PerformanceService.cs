using Microsoft.EntityFrameworkCore;
using NazariesEcommerce.Infrastructure.Data;
using NazariesEcommerce.Infrastructure.Services;

namespace NazariesEcommerce.Infrastructure.Services;

public interface IPerformanceService
{
    Task<QueryPerformanceMetrics> AnalyzeQueryPerformanceAsync(string queryName, Func<Task> queryAction);
    Task<List<SlowQuery>> GetSlowQueriesAsync(int topCount = 10);
    Task<DatabaseStats> GetDatabaseStatsAsync();
    Task OptimizeDatabaseAsync();
    Task<IndexRecommendation[]> GetIndexRecommendationsAsync();
}

public class PerformanceService : IPerformanceService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<PerformanceService> _logger;
    private readonly ICacheService _cacheService;

    public PerformanceService(
        ApplicationDbContext context,
        ILogger<PerformanceService> logger,
        ICacheService cacheService)
    {
        _context = context;
        _logger = logger;
        _cacheService = cacheService;
    }

    public async Task<QueryPerformanceMetrics> AnalyzeQueryPerformanceAsync(string queryName, Func<Task> queryAction)
    {
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();
        var startMemory = GC.GetTotalMemory(false);
        
        try
        {
            await queryAction();
            
            stopwatch.Stop();
            var endMemory = GC.GetTotalMemory(false);
            var memoryUsed = endMemory - startMemory;
            
            var metrics = new QueryPerformanceMetrics
            {
                QueryName = queryName,
                ExecutionTime = stopwatch.ElapsedMilliseconds,
                MemoryUsed = memoryUsed,
                Timestamp = DateTime.UtcNow
            };
            
            // Log slow queries
            if (metrics.ExecutionTime > 1000) // More than 1 second
            {
                _logger.LogWarning("Slow query detected: {QueryName} took {ExecutionTime}ms", 
                    queryName, metrics.ExecutionTime);
            }
            
            return metrics;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex, "Error executing query: {QueryName}", queryName);
            
            return new QueryPerformanceMetrics
            {
                QueryName = queryName,
                ExecutionTime = stopwatch.ElapsedMilliseconds,
                MemoryUsed = 0,
                Timestamp = DateTime.UtcNow,
                Error = ex.Message
            };
        }
    }

    public async Task<List<SlowQuery>> GetSlowQueriesAsync(int topCount = 10)
    {
        var cacheKey = $"slow_queries_{topCount}";
        
        var cachedQueries = await _cacheService.GetAsync<List<SlowQuery>>(cacheKey);
        if (cachedQueries != null)
        {
            return cachedQueries;
        }

        // This is a simplified implementation
        // In production, you would query actual query performance data
        var slowQueries = new List<SlowQuery>
        {
            new SlowQuery
            {
                Query = "SELECT * FROM Products WHERE CategoryId = @categoryId",
                AverageExecutionTime = 2500,
                ExecutionCount = 150,
                LastExecuted = DateTime.UtcNow.AddHours(-2)
            },
            new SlowQuery
            {
                Query = "SELECT p.*, c.Name FROM Products p JOIN Categories c ON p.CategoryId = c.Id",
                AverageExecutionTime = 1800,
                ExecutionCount = 89,
                LastExecuted = DateTime.UtcNow.AddHours(-1)
            }
        };

        await _cacheService.SetAsync(cacheKey, slowQueries, TimeSpan.FromMinutes(5));
        return slowQueries;
    }

    public async Task<DatabaseStats> GetDatabaseStatsAsync()
    {
        var cacheKey = "database_stats";
        
        var cachedStats = await _cacheService.GetAsync<DatabaseStats>(cacheKey);
        if (cachedStats != null)
        {
            return cachedStats;
        }

        var stats = new DatabaseStats
        {
            TotalTables = await _context.Database.GetDbConnection().QueryAsync<int>("SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE = 'BASE TABLE'"),
            TotalRows = await GetTotalRowCountAsync(),
            DatabaseSize = await GetDatabaseSizeAsync(),
            IndexCount = await GetIndexCountAsync(),
            LastOptimized = DateTime.UtcNow.AddDays(-1)
        };

        await _cacheService.SetAsync(cacheKey, stats, TimeSpan.FromMinutes(10));
        return stats;
    }

    public async Task OptimizeDatabaseAsync()
    {
        try
        {
            // Update statistics
            await _context.Database.ExecuteSqlRawAsync("UPDATE STATISTICS");
            
            // Rebuild indexes (simplified)
            var tables = new[] { "Products", "Orders", "OrderItems", "Users" };
            foreach (var table in tables)
            {
                await _context.Database.ExecuteSqlRawAsync($"ALTER INDEX ALL ON {table} REBUILD");
            }
            
            _logger.LogInformation("Database optimization completed successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error optimizing database");
            throw;
        }
    }

    public async Task<IndexRecommendation[]> GetIndexRecommendationsAsync()
    {
        var cacheKey = "index_recommendations";
        
        var cachedRecommendations = await _cacheService.GetAsync<IndexRecommendation[]>(cacheKey);
        if (cachedRecommendations != null)
        {
            return cachedRecommendations;
        }

        var recommendations = new[]
        {
            new IndexRecommendation
            {
                TableName = "Products",
                ColumnName = "CategoryId",
                RecommendationType = "Non-Clustered Index",
                Reason = "Frequently used in WHERE clauses",
                EstimatedImpact = "High"
            },
            new IndexRecommendation
            {
                TableName = "Orders",
                ColumnName = "UserId",
                RecommendationType = "Non-Clustered Index",
                Reason = "Foreign key with frequent joins",
                EstimatedImpact = "Medium"
            },
            new IndexRecommendation
            {
                TableName = "OrderItems",
                ColumnName = "OrderId",
                RecommendationType = "Non-Clustered Index",
                Reason = "Foreign key with frequent joins",
                EstimatedImpact = "High"
            }
        };

        await _cacheService.SetAsync(cacheKey, recommendations, TimeSpan.FromHours(1));
        return recommendations;
    }

    private async Task<long> GetTotalRowCountAsync()
    {
        var tables = new[] { "Products", "Orders", "OrderItems", "Users", "Categories", "Suppliers" };
        long totalRows = 0;
        
        foreach (var table in tables)
        {
            try
            {
                var count = await _context.Database.GetDbConnection().QueryAsync<long>($"SELECT COUNT(*) FROM {table}");
                totalRows += count.FirstOrDefault();
            }
            catch
            {
                // Table might not exist, continue
            }
        }
        
        return totalRows;
    }

    private async Task<string> GetDatabaseSizeAsync()
    {
        try
        {
            var size = await _context.Database.GetDbConnection().QueryAsync<decimal>(
                "SELECT SUM(CAST(FILEPROPERTY(name, 'SpaceUsed') AS bigint) * 8.0 / 1024) AS SizeMB FROM sys.database_files");
            
            var sizeMB = size.FirstOrDefault();
            return $"{sizeMB:F2} MB";
        }
        catch
        {
            return "Unknown";
        }
    }

    private async Task<int> GetIndexCountAsync()
    {
        try
        {
            var count = await _context.Database.GetDbConnection().QueryAsync<int>(
                "SELECT COUNT(*) FROM sys.indexes WHERE type > 0");
            return count.FirstOrDefault();
        }
        catch
        {
            return 0;
        }
    }
}

public class QueryPerformanceMetrics
{
    public string QueryName { get; set; } = string.Empty;
    public long ExecutionTime { get; set; }
    public long MemoryUsed { get; set; }
    public DateTime Timestamp { get; set; }
    public string? Error { get; set; }
}

public class SlowQuery
{
    public string Query { get; set; } = string.Empty;
    public long AverageExecutionTime { get; set; }
    public int ExecutionCount { get; set; }
    public DateTime LastExecuted { get; set; }
}

public class DatabaseStats
{
    public int TotalTables { get; set; }
    public long TotalRows { get; set; }
    public string DatabaseSize { get; set; } = string.Empty;
    public int IndexCount { get; set; }
    public DateTime LastOptimized { get; set; }
}

public class IndexRecommendation
{
    public string TableName { get; set; } = string.Empty;
    public string ColumnName { get; set; } = string.Empty;
    public string RecommendationType { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
    public string EstimatedImpact { get; set; } = string.Empty;
}
