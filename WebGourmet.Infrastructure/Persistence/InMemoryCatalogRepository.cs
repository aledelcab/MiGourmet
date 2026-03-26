using WebGourmet.Application.Abstractions.Persistence;
using WebGourmet.Domain.Entities;

namespace WebGourmet.Infrastructure.Persistence;

internal sealed class InMemoryCatalogRepository(InMemoryDataStore dataStore) : ICatalogRepository
{
    public Task<IReadOnlyCollection<Product>> GetFeaturedAsync(CancellationToken cancellationToken)
    {
        var desiredOrder = new[]
        {
            "hueva-de-mujol-curada",
            "hueva-de-atun-seleccion",
            "mojama-de-almadraba"
        };

        var featured = dataStore.Products.Values
            .Where(x => x.IsHighlighted)
            .OrderBy(x =>
            {
                var index = Array.IndexOf(desiredOrder, x.Slug);
                return index < 0 ? int.MaxValue : index;
            })
            .ToArray();

        return Task.FromResult<IReadOnlyCollection<Product>>(featured);
    }

    public Task<IReadOnlyCollection<Product>> GetAllAsync(CancellationToken cancellationToken)
    {
        var all = dataStore.Products.Values.OrderBy(x => x.Name).ToArray();
        return Task.FromResult<IReadOnlyCollection<Product>>(all);
    }

    public Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        dataStore.Products.TryGetValue(id, out var product);
        return Task.FromResult(product);
    }

    public Task<Product?> GetBySlugAsync(string slug, CancellationToken cancellationToken)
    {
        var product = dataStore.Products.Values.FirstOrDefault(x => x.Slug == slug);
        return Task.FromResult(product);
    }
}
