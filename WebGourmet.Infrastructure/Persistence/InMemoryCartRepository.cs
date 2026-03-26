using WebGourmet.Application.Abstractions.Persistence;
using WebGourmet.Domain.Entities;

namespace WebGourmet.Infrastructure.Persistence;

internal sealed class InMemoryCartRepository(InMemoryDataStore dataStore) : ICartRepository
{
    public Task<Cart> GetOrCreateAsync(Guid cartId, CancellationToken cancellationToken)
    {
        var cart = dataStore.Carts.GetOrAdd(cartId, static id => new Cart(id));
        return Task.FromResult(cart);
    }

    public Task SaveAsync(Cart cart, CancellationToken cancellationToken)
    {
        dataStore.Carts[cart.Id] = cart;
        return Task.CompletedTask;
    }

    public Task ClearAsync(Guid cartId, CancellationToken cancellationToken)
    {
        dataStore.Carts.TryRemove(cartId, out _);
        return Task.CompletedTask;
    }
}
