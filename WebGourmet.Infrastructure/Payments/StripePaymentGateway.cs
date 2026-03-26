using WebGourmet.Application.Abstractions.Payments;
using WebGourmet.Infrastructure.Configuration;

namespace WebGourmet.Infrastructure.Payments;

internal sealed class StripePaymentGateway(PaymentOptions options) : IPaymentGateway
{
    public string Provider => "Stripe";

    public Task<PaymentResult> ProcessAsync(PaymentRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(options.Stripe.SecretKey))
        {
            return Task.FromResult(new PaymentResult(
                false,
                string.Empty,
                "Stripe no configurado: falta Payments:Stripe:SecretKey."));
        }

        // Punto de extension: integrar SDK oficial de Stripe y reemplazar esta simulacion.
        var reference = $"STRIPE-SIM-{DateTimeOffset.UtcNow:yyyyMMddHHmmss}-{request.OrderId.ToString()[..8]}";
        return Task.FromResult(new PaymentResult(true, reference));
    }
}
