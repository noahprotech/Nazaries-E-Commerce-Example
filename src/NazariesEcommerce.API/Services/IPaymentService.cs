using NazariesEcommerce.Core.Entities;

namespace NazariesEcommerce.API.Services;

public interface IPaymentService
{
    Task<Payment> ProcessPaymentAsync(Payment payment);
    Task<Payment?> GetPaymentByIdAsync(int id);
    Task<Payment?> GetPaymentByTransactionIdAsync(string transactionId);
    Task<bool> RefundPaymentAsync(int paymentId, decimal amount);
    Task<bool> CancelPaymentAsync(int paymentId);
    Task<IEnumerable<Payment>> GetPaymentsByOrderIdAsync(int orderId);
}
