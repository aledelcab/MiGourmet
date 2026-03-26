namespace WebGourmet.Application.DTOs;

public sealed record HomePageDto(
    string Brand,
    string HeroBadge,
    string HeroTitle,
    string HeroSubtitle,
    IReadOnlyCollection<ProductCardDto> FeaturedProducts);
