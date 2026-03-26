using WebGourmet.Application.Abstractions.Persistence;
using WebGourmet.Application.Common.Cqrs;
using WebGourmet.Application.DTOs;

namespace WebGourmet.Application.Features.Cart;

public sealed record GetCartQuery(Guid CartId) : IQuery<CartDto>;

public sealed class GetCartQueryHandler(ICartRepository cartRepository)
    : IRequestHandler<GetCartQuery, CartDto>
{
    public async Task<CartDto> Handle(GetCartQuery request, CancellationToken cancellationToken)
    {
        var cart = await cartRepository.GetOrCreateAsync(request.CartId, cancellationToken);
        return cart.ToDto();
    }
}
