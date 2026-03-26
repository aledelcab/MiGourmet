using WebGourmet.Application.Abstractions.Persistence;
using WebGourmet.Application.Common;
using WebGourmet.Application.Common.Cqrs;
using WebGourmet.Application.DTOs;

namespace WebGourmet.Application.Features.Catalog;

public sealed record GetProductBySlugQuery(string Slug) : IQuery<Result<ProductCardDto>>;

public sealed class GetProductBySlugQueryHandler(ICatalogRepository catalogRepository)
    : IRequestHandler<GetProductBySlugQuery, Result<ProductCardDto>>
{
    public async Task<Result<ProductCardDto>> Handle(GetProductBySlugQuery request, CancellationToken cancellationToken)
    {
        var product = await catalogRepository.GetBySlugAsync(request.Slug, cancellationToken);
        if (product is null)
        {
            return Result<ProductCardDto>.Failure("Product not found.");
        }

        return Result<ProductCardDto>.Success(new ProductCardDto(
            product.Id,
            product.Slug,
            product.Name,
            product.Category,
            product.Tagline,
            product.Description,
            product.ImageUrl,
            product.Price.Amount,
            product.Price.Currency));
    }
}
