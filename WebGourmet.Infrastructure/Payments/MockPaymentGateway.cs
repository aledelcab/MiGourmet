using WebGourmet.Application.Abstractions.Payments;

namespace WebGourmet.Infrastructure.Payments;

internal sealed class MockPaymentGateway : IPaymentGateway
{
    public string Provider => "Mock";

    public Task<PaymentResult> ProcessAsync(PaymentRequest request, CancellationToken cancellationToken)
    {
        var reference = $"MOCK-{DateTimeOffset.UtcNow:yyyyMMddHHmmss}-{request.OrderId.ToString()[..8]}";
        return Task.FromResult(new PaymentResult(true, reference));
    }
}
