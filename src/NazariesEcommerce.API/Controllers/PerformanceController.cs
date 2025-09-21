using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NazariesEcommerce.Infrastructure.Services;

namespace NazariesEcommerce.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class PerformanceController : ControllerBase
{
    private readonly IPerformanceService _performanceService;
    private readonly ILogger<PerformanceController> _logger;

    public PerformanceController(
        IPerformanceService performanceService,
        ILogger<PerformanceController> logger)
    {
        _performanceService = performanceService;
        _logger = logger;
    }

    [HttpGet("slow-queries")]
    public async Task<ActionResult<IEnumerable<SlowQuery>>> GetSlowQueries([FromQuery] int topCount = 10)
    {
        try
        {
            var slowQueries = await _performanceService.GetSlowQueriesAsync(topCount);
            return Ok(slowQueries);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving slow queries");
            return StatusCode(500, "An error occurred while retrieving slow queries");
        }
    }

    [HttpGet("database-stats")]
    public async Task<ActionResult<DatabaseStats>> GetDatabaseStats()
    {
        try
        {
            var stats = await _performanceService.GetDatabaseStatsAsync();
            return Ok(stats);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving database stats");
            return StatusCode(500, "An error occurred while retrieving database stats");
        }
    }

    [HttpGet("index-recommendations")]
    public async Task<ActionResult<IEnumerable<IndexRecommendation>>> GetIndexRecommendations()
    {
        try
        {
            var recommendations = await _performanceService.GetIndexRecommendationsAsync();
            return Ok(recommendations);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving index recommendations");
            return StatusCode(500, "An error occurred while retrieving index recommendations");
        }
    }

    [HttpPost("optimize")]
    public async Task<IActionResult> OptimizeDatabase()
    {
        try
        {
            await _performanceService.OptimizeDatabaseAsync();
            return Ok(new { message = "Database optimization completed successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error optimizing database");
            return StatusCode(500, "An error occurred while optimizing the database");
        }
    }

    [HttpPost("analyze-query")]
    public async Task<ActionResult<QueryPerformanceMetrics>> AnalyzeQuery(
        [FromBody] QueryAnalysisRequest request)
    {
        try
        {
            var metrics = await _performanceService.AnalyzeQueryPerformanceAsync(
                request.QueryName, 
                request.QueryAction);
            return Ok(metrics);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error analyzing query performance");
            return StatusCode(500, "An error occurred while analyzing query performance");
        }
    }
}

public class QueryAnalysisRequest
{
    public string QueryName { get; set; } = string.Empty;
    public Func<Task> QueryAction { get; set; } = null!;
}
