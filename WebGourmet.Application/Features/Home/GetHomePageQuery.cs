using WebGourmet.Application.Abstractions.Persistence;
using WebGourmet.Application.Common.Cqrs;
using WebGourmet.Application.DTOs;

namespace WebGourmet.Application.Features.Home;

public sealed record GetHomePageQuery : IQuery<HomePageDto>;

public sealed class GetHomePageQueryHandler(ICatalogRepository catalogRepository)
    : IRequestHandler<GetHomePageQuery, HomePageDto>
{
    public async Task<HomePageDto> Handle(GetHomePageQuery request, CancellationToken cancellationToken)
    {
        var products = await catalogRepository.GetFeaturedAsync(cancellationToken);

        var featured = products
            .Select(x => new ProductCardDto(
                x.Id,
                x.Slug,
                x.Name,
                x.Category,
                x.Tagline,
                x.Description,
                x.ImageUrl,
                x.Price.Amount,
                x.Price.Currency))
            .ToArray();

        return new HomePageDto(
            Brand: "Artisanal Gourmet",
            HeroBadge: "Edicion limitada 2026",
            HeroTitle: "La Esencia de lo Artesano",
            HeroSubtitle: "Seleccionamos solo aquello que el tiempo ha perfeccionado.",
            FeaturedProducts: featured);
    }
}
