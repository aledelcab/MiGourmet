using WebGourmet.Application.Abstractions.Persistence;
using WebGourmet.Application.Common;
using WebGourmet.Application.Common.Cqrs;
using WebGourmet.Application.DTOs;
using WebGourmet.Domain.Common;

namespace WebGourmet.Application.Features.Cart;

public sealed record UpdateCartItemQuantityCommand(Guid CartId, Guid ProductId, int Quantity) : ICommand<Result<CartDto>>;

public sealed class UpdateCartItemQuantityCommandHandler(ICartRepository cartRepository)
    : IRequestHandler<UpdateCartItemQuantityCommand, Result<CartDto>>
{
    public async Task<Result<CartDto>> Handle(UpdateCartItemQuantityCommand request, CancellationToken cancellationToken)
    {
        var cart = await cartRepository.GetOrCreateAsync(request.CartId, cancellationToken);

        try
        {
            cart.UpdateItem(request.ProductId, request.Quantity);
        }
        catch (DomainException ex)
        {
            return Result<CartDto>.Failure(ex.Message);
        }

        await cartRepository.SaveAsync(cart, cancellationToken);
        return Result<CartDto>.Success(cart.ToDto());
    }
}
