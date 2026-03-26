namespace WebGourmet.Application.DTOs;

public sealed record ProductCardDto(
    Guid Id,
    string Slug,
    string Name,
    string Category,
    string Tagline,
    string Description,
    string ImageUrl,
    decimal Price,
    string Currency);
