namespace WebGourmet.Application.DTOs;

public sealed record CartDto(
    Guid CartId,
    IReadOnlyCollection<CartItemDto> Items,
    decimal Total,
    string Currency);
