namespace WebGourmet.Application.DTOs;

public sealed record CartItemDto(
    Guid ProductId,
    string Name,
    decimal UnitPrice,
    int Quantity,
    decimal Total,
    string Currency);
