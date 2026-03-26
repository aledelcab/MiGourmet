using WebGourmet.Application.Abstractions.Persistence;
using WebGourmet.Application.Common.Cqrs;
using WebGourmet.Application.DTOs;

namespace WebGourmet.Application.Features.Cart;

public sealed record RemoveItemFromCartCommand(Guid CartId, Guid ProductId) : ICommand<CartDto>;

public sealed class RemoveItemFromCartCommandHandler(ICartRepository cartRepository)
    : IRequestHandler<RemoveItemFromCartCommand, CartDto>
{
    public async Task<CartDto> Handle(RemoveItemFromCartCommand request, CancellationToken cancellationToken)
    {
        var cart = await cartRepository.GetOrCreateAsync(request.CartId, cancellationToken);
        cart.RemoveItem(request.ProductId);

        await cartRepository.SaveAsync(cart, cancellationToken);
        return cart.ToDto();
    }
}
