namespace WebGourmet.Application.Abstractions.Payments;

public sealed record PaymentResult(bool IsSuccess, string PaymentReference, string? FailureReason = null);
