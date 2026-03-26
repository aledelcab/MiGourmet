namespace WebGourmet.Application.Abstractions.Payments;

public sealed record PaymentRequest(
    Guid OrderId,
    decimal Amount,
    string Currency,
    string CustomerEmail,
    string Description);
