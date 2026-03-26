namespace WebGourmet.Application.Abstractions.Payments;

public interface IPaymentGatewayFactory
{
    IPaymentGateway Resolve(string provider);
}
