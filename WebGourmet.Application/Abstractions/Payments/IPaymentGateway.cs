namespace WebGourmet.Application.Abstractions.Payments;

public interface IPaymentGateway
{
    string Provider { get; }
    Task<PaymentResult> ProcessAsync(PaymentRequest request, CancellationToken cancellationToken);
}
