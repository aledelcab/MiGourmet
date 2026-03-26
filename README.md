# WebGourmet (.NET 10)

Tienda online en `.NET 10` con arquitectura limpia:

- `WebGourmet.Domain`: entidades y reglas de negocio.
- `WebGourmet.Application`: CQRS ligero (comandos/queries/handlers), DTOs y contratos.
- `WebGourmet.Infrastructure`: persistencia en memoria, seed de catalogo y pasarelas de pago (`Mock` + `Stripe` preparada).
- `WebGourmet.Web`: Minimal API + frontend premium (home, carrito y checkout).

## Ejecutar

```bash
dotnet build WebGourmet.slnx
dotnet run --project WebGourmet.Web/WebGourmet.Web.csproj
```

Abrir en navegador la URL mostrada por Kestrel.

## API principal

- `GET /api/home`
- `GET /api/catalog/products`
- `GET /api/catalog/products/{slug}`
- `GET /api/cart/{cartId}`
- `POST /api/cart/{cartId}/items`
- `PUT /api/cart/{cartId}/items/{productId}`
- `DELETE /api/cart/{cartId}/items/{productId}`
- `POST /api/checkout`

## Pagos

`appsettings.json` incluye configuracion base:

- `Payments:DefaultProvider` (`Mock` o `Stripe`)
- `Payments:Stripe:SecretKey`
- `Payments:Stripe:PublishableKey`

`StripePaymentGateway` queda preparado como punto de extension para integrar SDK oficial.
