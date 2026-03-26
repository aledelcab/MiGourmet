using WebGourmet.Domain.Entities;

namespace WebGourmet.Application.Abstractions.Persistence;

public interface ICartRepository
{
    Task<Cart> GetOrCreateAsync(Guid cartId, CancellationToken cancellationToken);
    Task SaveAsync(Cart cart, CancellationToken cancellationToken);
    Task ClearAsync(Guid cartId, CancellationToken cancellationToken);
}
