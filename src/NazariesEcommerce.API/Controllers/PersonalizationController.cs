using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NazariesEcommerce.API.Services;

namespace NazariesEcommerce.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PersonalizationController : ControllerBase
{
    private readonly IPersonalizationService _personalizationService;
    private readonly ILogger<PersonalizationController> _logger;

    public PersonalizationController(
        IPersonalizationService personalizationService,
        ILogger<PersonalizationController> logger)
    {
        _personalizationService = personalizationService;
        _logger = logger;
    }

    [HttpGet("products")]
    public async Task<ActionResult<IEnumerable<object>>> GetPersonalizedProducts([FromQuery] int count = 10)
    {
        try
        {
            var userId = GetCurrentUserId();
            var products = await _personalizationService.GetPersonalizedProductsAsync(userId, count);
            return Ok(products);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving personalized products");
            return StatusCode(500, "An error occurred while retrieving personalized products");
        }
    }

    [HttpGet("recommendations/{productId}")]
    public async Task<ActionResult<IEnumerable<object>>> GetRecommendedProducts(int productId, [FromQuery] int count = 5)
    {
        try
        {
            var userId = GetCurrentUserId();
            var products = await _personalizationService.GetRecommendedProductsAsync(userId, productId, count);
            return Ok(products);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving recommended products for product ID: {ProductId}", productId);
            return StatusCode(500, "An error occurred while retrieving recommended products");
        }
    }

    [HttpGet("trending")]
    public async Task<ActionResult<IEnumerable<object>>> GetTrendingProducts([FromQuery] int count = 8)
    {
        try
        {
            var userId = GetCurrentUserId();
            var products = await _personalizationService.GetTrendingProductsAsync(userId, count);
            return Ok(products);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving trending products");
            return StatusCode(500, "An error occurred while retrieving trending products");
        }
    }

    [HttpGet("recently-viewed")]
    public async Task<ActionResult<IEnumerable<object>>> GetRecentlyViewedProducts([FromQuery] int count = 5)
    {
        try
        {
            var userId = GetCurrentUserId();
            var products = await _personalizationService.GetRecentlyViewedProductsAsync(userId, count);
            return Ok(products);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving recently viewed products");
            return StatusCode(500, "An error occurred while retrieving recently viewed products");
        }
    }

    [HttpGet("preferences")]
    public async Task<ActionResult<Dictionary<string, string>>> GetUserPreferences()
    {
        try
        {
            var userId = GetCurrentUserId();
            var preferences = await _personalizationService.GetUserPreferencesAsync(userId);
            return Ok(preferences);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving user preferences");
            return StatusCode(500, "An error occurred while retrieving user preferences");
        }
    }

    [HttpPost("preferences")]
    public async Task<IActionResult> UpdateUserPreferences([FromBody] PreferenceUpdateRequest request)
    {
        try
        {
            var userId = GetCurrentUserId();
            await _personalizationService.UpdateUserPreferencesAsync(userId, request.Key, request.Value);
            return Ok();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating user preferences");
            return StatusCode(500, "An error occurred while updating user preferences");
        }
    }

    [HttpPost("track/view")]
    public async Task<IActionResult> TrackProductView([FromBody] ProductViewRequest request)
    {
        try
        {
            var userId = GetCurrentUserId();
            await _personalizationService.TrackProductViewAsync(userId, request.ProductId);
            return Ok();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error tracking product view for product ID: {ProductId}", request.ProductId);
            return StatusCode(500, "An error occurred while tracking product view");
        }
    }

    [HttpPost("track/purchase")]
    public async Task<IActionResult> TrackProductPurchase([FromBody] ProductPurchaseRequest request)
    {
        try
        {
            var userId = GetCurrentUserId();
            await _personalizationService.TrackProductPurchaseAsync(userId, request.ProductId, request.Quantity);
            return Ok();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error tracking product purchase for product ID: {ProductId}", request.ProductId);
            return StatusCode(500, "An error occurred while tracking product purchase");
        }
    }

    [HttpGet("campaigns/{campaignId}")]
    public async Task<ActionResult<IEnumerable<object>>> GetCampaignProducts(string campaignId, [FromQuery] int count = 10)
    {
        try
        {
            var userId = GetCurrentUserId();
            var products = await _personalizationService.GetCampaignProductsAsync(campaignId, userId, count);
            return Ok(products);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving campaign products for campaign: {CampaignId}", campaignId);
            return StatusCode(500, "An error occurred while retrieving campaign products");
        }
    }

    private int GetCurrentUserId()
    {
        // In a real application, you would extract this from the JWT token
        // For demo purposes, returning a hardcoded user ID
        return 1;
    }
}

public class PreferenceUpdateRequest
{
    public string Key { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
}

public class ProductViewRequest
{
    public int ProductId { get; set; }
}

public class ProductPurchaseRequest
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}
