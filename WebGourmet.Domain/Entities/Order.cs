using WebGourmet.Domain.ValueObjects;

namespace WebGourmet.Domain.Entities;

public enum OrderStatus
{
    PendingPayment = 1,
    Paid = 2,
    PaymentFailed = 3
}

public sealed class Order
{
    public Guid Id { get; init; }
    public Guid CartId { get; init; }
    public required string CustomerName { get; init; }
    public required string CustomerEmail { get; init; }
    public required string ShippingAddress { get; init; }
    public required Money Total { get; init; }
    public required string PaymentProvider { get; init; }
    public DateTimeOffset CreatedAtUtc { get; init; }
    public OrderStatus Status { get; private set; } = OrderStatus.PendingPayment;
    public string? PaymentReference { get; private set; }

    public void MarkAsPaid(string paymentReference)
    {
        PaymentReference = paymentReference;
        Status = OrderStatus.Paid;
    }

    public void MarkPaymentFailed()
    {
        Status = OrderStatus.PaymentFailed;
    }
}
