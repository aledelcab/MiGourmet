using WebGourmet.Application.Abstractions.Persistence;
using WebGourmet.Application.Common;
using WebGourmet.Application.Common.Cqrs;
using WebGourmet.Application.DTOs;

namespace WebGourmet.Application.Features.Cart;

public sealed record AddItemToCartCommand(Guid CartId, Guid ProductId, int Quantity) : ICommand<Result<CartDto>>;

public sealed class AddItemToCartCommandHandler(ICartRepository cartRepository, ICatalogRepository catalogRepository)
    : IRequestHandler<AddItemToCartCommand, Result<CartDto>>
{
    public async Task<Result<CartDto>> Handle(AddItemToCartCommand request, CancellationToken cancellationToken)
    {
        var product = await catalogRepository.GetByIdAsync(request.ProductId, cancellationToken);
        if (product is null)
        {
            return Result<CartDto>.Failure("Product not found.");
        }

        var cart = await cartRepository.GetOrCreateAsync(request.CartId, cancellationToken);
        cart.AddItem(product, request.Quantity);
        await cartRepository.SaveAsync(cart, cancellationToken);

        return Result<CartDto>.Success(cart.ToDto());
    }
}
