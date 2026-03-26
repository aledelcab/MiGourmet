using WebGourmet.Application.Abstractions.Payments;

namespace WebGourmet.Infrastructure.Payments;

internal sealed class PaymentGatewayFactory(IEnumerable<IPaymentGateway> gateways) : IPaymentGatewayFactory
{
    private readonly Dictionary<string, IPaymentGateway> _gateways = gateways
        .ToDictionary(g => g.Provider, StringComparer.OrdinalIgnoreCase);

    public IPaymentGateway Resolve(string provider)
    {
        if (_gateways.TryGetValue(provider, out var gateway))
        {
            return gateway;
        }

        throw new InvalidOperationException($"Payment provider '{provider}' is not supported.");
    }
}
