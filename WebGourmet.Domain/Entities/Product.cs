using WebGourmet.Domain.ValueObjects;

namespace WebGourmet.Domain.Entities;

public sealed class Product
{
    public Guid Id { get; init; }
    public required string Slug { get; init; }
    public required string Name { get; init; }
    public required string Category { get; init; }
    public required string Tagline { get; init; }
    public required string Description { get; init; }
    public required string ImageUrl { get; init; }
    public required Money Price { get; init; }
    public bool IsHighlighted { get; init; }
}
