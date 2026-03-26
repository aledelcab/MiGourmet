using WebGourmet.Domain.Entities;

namespace WebGourmet.Application.Abstractions.Persistence;

public interface ICatalogRepository
{
    Task<IReadOnlyCollection<Product>> GetFeaturedAsync(CancellationToken cancellationToken);
    Task<IReadOnlyCollection<Product>> GetAllAsync(CancellationToken cancellationToken);
    Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<Product?> GetBySlugAsync(string slug, CancellationToken cancellationToken);
}
