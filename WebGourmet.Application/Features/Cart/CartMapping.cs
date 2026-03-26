using WebGourmet.Application.DTOs;
using WebGourmet.Domain.Entities;

namespace WebGourmet.Application.Features.Cart;

internal static class CartMapping
{
    public static CartDto ToDto(this WebGourmet.Domain.Entities.Cart cart)
    {
        var items = cart.Items
            .Select(x => new CartItemDto(
                x.ProductId,
                x.Name,
                x.UnitPrice.Amount,
                x.Quantity,
                x.Total.Amount,
                x.UnitPrice.Currency))
            .ToArray();

        return new CartDto(cart.Id, items, cart.Total.Amount, cart.Total.Currency);
    }
}
