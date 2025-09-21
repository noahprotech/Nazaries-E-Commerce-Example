using Microsoft.EntityFrameworkCore;
using NazariesEcommerce.Core.Entities;
using NazariesEcommerce.Infrastructure.Data;
using NazariesEcommerce.Infrastructure.Services;

namespace NazariesEcommerce.API.Services;

public class PaymentService : IPaymentService
{
    private readonly ApplicationDbContext _context;
    private readonly ICacheService _cacheService;
    private readonly ILogger<PaymentService> _logger;

    public PaymentService(
        ApplicationDbContext context,
        ICacheService cacheService,
        ILogger<PaymentService> logger)
    {
        _context = context;
        _cacheService = cacheService;
        _logger = logger;
    }

    public async Task<Payment> ProcessPaymentAsync(Payment payment)
    {
        try
        {
            // Generate transaction ID
            payment.TransactionId = await GenerateTransactionIdAsync();
            payment.Status = PaymentStatus.Processing;

            _context.Payments.Add(payment);
            await _context.SaveChangesAsync();

            // Simulate payment processing
            var success = await SimulatePaymentProcessingAsync(payment);
            
            if (success)
            {
                payment.Status = PaymentStatus.Completed;
                payment.ProcessedAt = DateTime.UtcNow;
            }
            else
            {
                payment.Status = PaymentStatus.Failed;
                payment.FailureReason = "Payment processing failed";
            }

            await _context.SaveChangesAsync();

            // Update order status if payment was successful
            if (success)
            {
                var order = await _context.Orders.FindAsync(payment.OrderId);
                if (order != null)
                {
                    order.Status = OrderStatus.Confirmed;
                    await _context.SaveChangesAsync();
                }
            }

            return payment;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing payment for order {OrderId}", payment.OrderId);
            payment.Status = PaymentStatus.Failed;
            payment.FailureReason = ex.Message;
            await _context.SaveChangesAsync();
            throw;
        }
    }

    public async Task<Payment?> GetPaymentByIdAsync(int id)
    {
        var cacheKey = $"payment_{id}";
        
        var cachedPayment = await _cacheService.GetAsync<Payment>(cacheKey);
        if (cachedPayment != null)
        {
            return cachedPayment;
        }

        var payment = await _context.Payments
            .Include(p => p.Order)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (payment != null)
        {
            await _cacheService.SetAsync(cacheKey, payment, TimeSpan.FromMinutes(15));
        }

        return payment;
    }

    public async Task<Payment?> GetPaymentByTransactionIdAsync(string transactionId)
    {
        var cacheKey = $"payment_transaction_{transactionId}";
        
        var cachedPayment = await _cacheService.GetAsync<Payment>(cacheKey);
        if (cachedPayment != null)
        {
            return cachedPayment;
        }

        var payment = await _context.Payments
            .Include(p => p.Order)
            .FirstOrDefaultAsync(p => p.TransactionId == transactionId);

        if (payment != null)
        {
            await _cacheService.SetAsync(cacheKey, payment, TimeSpan.FromMinutes(15));
        }

        return payment;
    }

    public async Task<bool> RefundPaymentAsync(int paymentId, decimal amount)
    {
        try
        {
            var payment = await _context.Payments.FindAsync(paymentId);
            if (payment == null || payment.Status != PaymentStatus.Completed)
            {
                return false;
            }

            // Create refund payment record
            var refundPayment = new Payment
            {
                OrderId = payment.OrderId,
                TransactionId = await GenerateTransactionIdAsync(),
                Amount = -amount, // Negative amount for refund
                Method = payment.Method,
                Status = PaymentStatus.Refunded,
                ProcessedAt = DateTime.UtcNow,
                GatewayResponse = $"Refund for payment {payment.TransactionId}"
            };

            _context.Payments.Add(refundPayment);
            await _context.SaveChangesAsync();

            // Clear payment cache
            await _cacheService.RemoveAsync($"payment_{paymentId}");
            await _cacheService.RemoveAsync($"payment_transaction_{payment.TransactionId}");

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error refunding payment {PaymentId}", paymentId);
            return false;
        }
    }

    public async Task<bool> CancelPaymentAsync(int paymentId)
    {
        try
        {
            var payment = await _context.Payments.FindAsync(paymentId);
            if (payment == null || payment.Status != PaymentStatus.Pending)
            {
                return false;
            }

            payment.Status = PaymentStatus.Cancelled;
            payment.ProcessedAt = DateTime.UtcNow;
            payment.FailureReason = "Payment cancelled by user";

            await _context.SaveChangesAsync();

            // Clear payment cache
            await _cacheService.RemoveAsync($"payment_{paymentId}");
            await _cacheService.RemoveAsync($"payment_transaction_{payment.TransactionId}");

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error cancelling payment {PaymentId}", paymentId);
            return false;
        }
    }

    public async Task<IEnumerable<Payment>> GetPaymentsByOrderIdAsync(int orderId)
    {
        var cacheKey = $"payments_order_{orderId}";
        
        var cachedPayments = await _cacheService.GetAsync<IEnumerable<Payment>>(cacheKey);
        if (cachedPayments != null)
        {
            return cachedPayments;
        }

        var payments = await _context.Payments
            .Where(p => p.OrderId == orderId)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();

        await _cacheService.SetAsync(cacheKey, payments, TimeSpan.FromMinutes(10));
        return payments;
    }

    private async Task<string> GenerateTransactionIdAsync()
    {
        var prefix = "TXN";
        var timestamp = DateTime.UtcNow.ToString("yyyyMMddHHmmss");
        var random = new Random().Next(100000, 999999);
        return $"{prefix}{timestamp}{random}";
    }

    private async Task<bool> SimulatePaymentProcessingAsync(Payment payment)
    {
        // Simulate payment gateway processing delay
        await Task.Delay(2000);

        // Simulate 95% success rate
        var random = new Random();
        return random.NextDouble() > 0.05;
    }
}
