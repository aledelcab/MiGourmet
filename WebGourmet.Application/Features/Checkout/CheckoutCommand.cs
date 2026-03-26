using WebGourmet.Application.Abstractions.Payments;
using WebGourmet.Application.Abstractions.Persistence;
using WebGourmet.Application.Common;
using WebGourmet.Application.Common.Cqrs;
using WebGourmet.Domain.Common;
using WebGourmet.Domain.Entities;

namespace WebGourmet.Application.Features.Checkout;

public sealed record CheckoutCommand(
    Guid CartId,
    string CustomerName,
    string CustomerEmail,
    string ShippingAddress,
    string PaymentProvider) : ICommand<Result<CheckoutResponse>>;

public sealed record CheckoutResponse(Guid OrderId, string Status, string PaymentReference, decimal Total, string Currency);

public sealed class CheckoutCommandHandler(
    ICartRepository cartRepository,
    IOrderRepository orderRepository,
    IPaymentGatewayFactory paymentGatewayFactory)
    : IRequestHandler<CheckoutCommand, Result<CheckoutResponse>>
{
    public async Task<Result<CheckoutResponse>> Handle(CheckoutCommand request, CancellationToken cancellationToken)
    {
        var cart = await cartRepository.GetOrCreateAsync(request.CartId, cancellationToken);

        try
        {
            cart.EnsureHasItems();
        }
        catch (DomainException ex)
        {
            return Result<CheckoutResponse>.Failure(ex.Message);
        }

        var order = new Order
        {
            Id = Guid.NewGuid(),
            CartId = cart.Id,
            CustomerName = request.CustomerName,
            CustomerEmail = request.CustomerEmail,
            ShippingAddress = request.ShippingAddress,
            Total = cart.Total,
            PaymentProvider = request.PaymentProvider,
            CreatedAtUtc = DateTimeOffset.UtcNow
        };

        var gateway = paymentGatewayFactory.Resolve(request.PaymentProvider);
        var payment = await gateway.ProcessAsync(new PaymentRequest(
            order.Id,
            order.Total.Amount,
            order.Total.Currency,
            order.CustomerEmail,
            $"Pedido Web Gourmet {order.Id}"), cancellationToken);

        if (!payment.IsSuccess)
        {
            order.MarkPaymentFailed();
            await orderRepository.AddAsync(order, cancellationToken);
            return Result<CheckoutResponse>.Failure(payment.FailureReason ?? "Payment failed.");
        }

        order.MarkAsPaid(payment.PaymentReference);
        await orderRepository.AddAsync(order, cancellationToken);
        await cartRepository.ClearAsync(cart.Id, cancellationToken);

        return Result<CheckoutResponse>.Success(new CheckoutResponse(
            order.Id,
            order.Status.ToString(),
            payment.PaymentReference,
            order.Total.Amount,
            order.Total.Currency));
    }
}
