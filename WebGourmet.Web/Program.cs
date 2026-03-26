using WebGourmet.Application;
using WebGourmet.Application.Common.Cqrs;
using WebGourmet.Application.Features.Cart;
using WebGourmet.Application.Features.Catalog;
using WebGourmet.Application.Features.Checkout;
using WebGourmet.Application.Features.Home;
using WebGourmet.Infrastructure;
using WebGourmet.Infrastructure.Configuration;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapGet("/health", () => Results.Ok(new { status = "ok", utc = DateTimeOffset.UtcNow }));

app.MapGet("/api/home", async (IRequestDispatcher dispatcher, CancellationToken ct) =>
{
    var home = await dispatcher.Send(new GetHomePageQuery(), ct);
    return Results.Ok(home);
});

app.MapGet("/api/catalog/products", async (IRequestDispatcher dispatcher, CancellationToken ct) =>
{
    var home = await dispatcher.Send(new GetHomePageQuery(), ct);
    return Results.Ok(home.FeaturedProducts);
});

app.MapGet("/api/catalog/products/{slug}", async (string slug, IRequestDispatcher dispatcher, CancellationToken ct) =>
{
    var result = await dispatcher.Send(new GetProductBySlugQuery(slug), ct);
    return result.IsSuccess
        ? Results.Ok(result.Value)
        : Results.NotFound(new { message = result.Error });
});

app.MapGet("/api/cart/{cartId:guid}", async (Guid cartId, IRequestDispatcher dispatcher, CancellationToken ct) =>
{
    var cart = await dispatcher.Send(new GetCartQuery(cartId), ct);
    return Results.Ok(cart);
});

app.MapPost("/api/cart/{cartId:guid}/items", async (Guid cartId, AddCartItemRequest request, IRequestDispatcher dispatcher, CancellationToken ct) =>
{
    var result = await dispatcher.Send(new AddItemToCartCommand(cartId, request.ProductId, request.Quantity), ct);
    return result.IsSuccess
        ? Results.Ok(result.Value)
        : Results.BadRequest(new { message = result.Error });
});

app.MapPut("/api/cart/{cartId:guid}/items/{productId:guid}", async (Guid cartId, Guid productId, UpdateCartItemRequest request, IRequestDispatcher dispatcher, CancellationToken ct) =>
{
    var result = await dispatcher.Send(new UpdateCartItemQuantityCommand(cartId, productId, request.Quantity), ct);
    return result.IsSuccess
        ? Results.Ok(result.Value)
        : Results.BadRequest(new { message = result.Error });
});

app.MapDelete("/api/cart/{cartId:guid}/items/{productId:guid}", async (Guid cartId, Guid productId, IRequestDispatcher dispatcher, CancellationToken ct) =>
{
    var cart = await dispatcher.Send(new RemoveItemFromCartCommand(cartId, productId), ct);
    return Results.Ok(cart);
});

app.MapPost("/api/checkout", async (
    CheckoutRequest request,
    IRequestDispatcher dispatcher,
    PaymentOptions paymentOptions,
    CancellationToken ct) =>
{
    var provider = string.IsNullOrWhiteSpace(request.PaymentProvider)
        ? paymentOptions.DefaultProvider
        : request.PaymentProvider;

    var result = await dispatcher.Send(new CheckoutCommand(
        request.CartId,
        request.CustomerName,
        request.CustomerEmail,
        request.ShippingAddress,
        provider), ct);

    return result.IsSuccess
        ? Results.Ok(result.Value)
        : Results.BadRequest(new { message = result.Error });
});

app.Run();

public sealed record AddCartItemRequest(Guid ProductId, int Quantity);
public sealed record UpdateCartItemRequest(int Quantity);

public sealed record CheckoutRequest(
    Guid CartId,
    string CustomerName,
    string CustomerEmail,
    string ShippingAddress,
    string PaymentProvider);
