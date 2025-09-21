using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NazariesEcommerce.API.Services;
using NazariesEcommerce.Core.Entities;

namespace NazariesEcommerce.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;
    private readonly IPaymentService _paymentService;
    private readonly ILogger<OrdersController> _logger;

    public OrdersController(
        IOrderService orderService,
        IPaymentService paymentService,
        ILogger<OrdersController> logger)
    {
        _orderService = orderService;
        _paymentService = paymentService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Order>>> GetOrders(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        try
        {
            // In a real application, you would get the user ID from the JWT token
            var userId = GetCurrentUserId();
            var orders = await _orderService.GetOrdersAsync(userId, page, pageSize);
            return Ok(orders);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving orders");
            return StatusCode(500, "An error occurred while retrieving orders");
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Order>> GetOrder(int id)
    {
        try
        {
            var order = await _orderService.GetOrderByIdAsync(id);
            if (order == null)
            {
                return NotFound();
            }

            // Check if user owns this order
            var userId = GetCurrentUserId();
            if (order.UserId != userId)
            {
                return Forbid();
            }

            return Ok(order);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving order with ID: {OrderId}", id);
            return StatusCode(500, "An error occurred while retrieving the order");
        }
    }

    [HttpGet("number/{orderNumber}")]
    public async Task<ActionResult<Order>> GetOrderByNumber(string orderNumber)
    {
        try
        {
            var order = await _orderService.GetOrderByNumberAsync(orderNumber);
            if (order == null)
            {
                return NotFound();
            }

            // Check if user owns this order
            var userId = GetCurrentUserId();
            if (order.UserId != userId)
            {
                return Forbid();
            }

            return Ok(order);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving order with number: {OrderNumber}", orderNumber);
            return StatusCode(500, "An error occurred while retrieving the order");
        }
    }

    [HttpPost]
    public async Task<ActionResult<Order>> CreateOrder([FromBody] Order order)
    {
        try
        {
            // Set user ID from JWT token
            order.UserId = GetCurrentUserId();

            var createdOrder = await _orderService.CreateOrderAsync(order);
            return CreatedAtAction(nameof(GetOrder), new { id = createdOrder.Id }, createdOrder);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating order");
            return StatusCode(500, "An error occurred while creating the order");
        }
    }

    [HttpPut("{id}/status")]
    public async Task<IActionResult> UpdateOrderStatus(int id, [FromBody] OrderStatusUpdateRequest request)
    {
        try
        {
            var order = await _orderService.UpdateOrderStatusAsync(id, request.Status);
            return Ok(order);
        }
        catch (ArgumentException)
        {
            return NotFound();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating order status for order ID: {OrderId}", id);
            return StatusCode(500, "An error occurred while updating the order status");
        }
    }

    [HttpPut("{id}/cancel")]
    public async Task<IActionResult> CancelOrder(int id)
    {
        try
        {
            var result = await _orderService.CancelOrderAsync(id);
            if (!result)
            {
                return NotFound();
            }
            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error cancelling order with ID: {OrderId}", id);
            return StatusCode(500, "An error occurred while cancelling the order");
        }
    }

    [HttpGet("status/{status}")]
    public async Task<ActionResult<IEnumerable<Order>>> GetOrdersByStatus(
        OrderStatus status,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        try
        {
            var orders = await _orderService.GetOrdersByStatusAsync(status, page, pageSize);
            return Ok(orders);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving orders by status: {Status}", status);
            return StatusCode(500, "An error occurred while retrieving orders");
        }
    }

    [HttpPost("{id}/payment")]
    public async Task<ActionResult<Payment>> ProcessPayment(int id, [FromBody] PaymentRequest request)
    {
        try
        {
            var order = await _orderService.GetOrderByIdAsync(id);
            if (order == null)
            {
                return NotFound();
            }

            var payment = new Payment
            {
                OrderId = id,
                Amount = order.TotalAmount,
                Method = request.Method,
                Status = PaymentStatus.Pending
            };

            var processedPayment = await _paymentService.ProcessPaymentAsync(payment);
            return Ok(processedPayment);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing payment for order ID: {OrderId}", id);
            return StatusCode(500, "An error occurred while processing the payment");
        }
    }

    [HttpGet("{id}/payments")]
    public async Task<ActionResult<IEnumerable<Payment>>> GetOrderPayments(int id)
    {
        try
        {
            var payments = await _paymentService.GetPaymentsByOrderIdAsync(id);
            return Ok(payments);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving payments for order ID: {OrderId}", id);
            return StatusCode(500, "An error occurred while retrieving payments");
        }
    }

    private int GetCurrentUserId()
    {
        // In a real application, you would extract this from the JWT token
        // For demo purposes, returning a hardcoded user ID
        return 1;
    }
}

public class OrderStatusUpdateRequest
{
    public OrderStatus Status { get; set; }
}

public class PaymentRequest
{
    public PaymentMethod Method { get; set; }
}
