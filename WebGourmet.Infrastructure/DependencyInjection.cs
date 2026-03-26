using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using WebGourmet.Application.Abstractions.Payments;
using WebGourmet.Application.Abstractions.Persistence;
using WebGourmet.Infrastructure.Configuration;
using WebGourmet.Infrastructure.Payments;
using WebGourmet.Infrastructure.Persistence;

namespace WebGourmet.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var paymentOptions = new PaymentOptions();
        configuration.GetSection(PaymentOptions.SectionName).Bind(paymentOptions);

        services.AddSingleton(paymentOptions);
        services.AddSingleton<InMemoryDataStore>();

        services.AddScoped<ICatalogRepository, InMemoryCatalogRepository>();
        services.AddScoped<ICartRepository, InMemoryCartRepository>();
        services.AddScoped<IOrderRepository, InMemoryOrderRepository>();

        services.AddScoped<IPaymentGateway, MockPaymentGateway>();
        services.AddScoped<IPaymentGateway, StripePaymentGateway>();
        services.AddScoped<IPaymentGatewayFactory, PaymentGatewayFactory>();

        return services;
    }
}
