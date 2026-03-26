using System.Collections.Concurrent;
using WebGourmet.Domain.Entities;
using WebGourmet.Domain.ValueObjects;

namespace WebGourmet.Infrastructure.Persistence;

internal sealed class InMemoryDataStore
{
    public ConcurrentDictionary<Guid, Product> Products { get; } = new();
    public ConcurrentDictionary<Guid, Cart> Carts { get; } = new();
    public ConcurrentDictionary<Guid, Order> Orders { get; } = new();

    public InMemoryDataStore()
    {
        SeedProducts();
    }

    private void SeedProducts()
    {
        var products = new[]
        {
            new Product
            {
                Id = Guid.Parse("5b4d08bf-a912-4104-a7ef-612652562f5a"),
                Slug = "hueva-de-mujol-curada",
                Name = "Hueva de Mujol",
                Category = "Curacion Marina",
                Tagline = "Salazon tradicional",
                Description = "Curada lentamente con sal marina para lograr textura firme, aroma limpio y final yodado.",
                ImageUrl = "https://images.unsplash.com/photo-1519708227418-c8fd9a32b7a2?auto=format&fit=crop&w=1200&q=80",
                Price = new Money(39m),
                IsHighlighted = true
            },
            new Product
            {
                Id = Guid.Parse("8be2e24e-e216-4052-aeb5-27f37364ee00"),
                Slug = "hueva-de-atun-seleccion",
                Name = "Hueva de Atun",
                Category = "Del Mar a la Mesa",
                Tagline = "Seleccion de lonja",
                Description = "Pieza noble de atun salada y oreada de forma natural para un sabor intenso y elegante.",
                ImageUrl = "https://images.unsplash.com/photo-1579631542720-3a87824fff86?auto=format&fit=crop&w=1200&q=80",
                Price = new Money(42m),
                IsHighlighted = true
            },
            new Product
            {
                Id = Guid.Parse("995f41f7-fcb2-4f09-be89-ddfef69b4c8a"),
                Slug = "mojama-de-almadraba",
                Name = "Mojama de Almadraba",
                Category = "Ancestral Atlantico",
                Tagline = "Corte supremo",
                Description = "Lomos de atun curados al viento de levante, con mineralidad profunda y persistencia larga.",
                ImageUrl = "https://images.unsplash.com/photo-1603048588665-791ca8aea617?auto=format&fit=crop&w=1200&q=80",
                Price = new Money(36.5m),
                IsHighlighted = true
            },
            new Product
            {
                Id = Guid.Parse("6608d724-7c7b-4560-b285-87cf31a9afad"),
                Slug = "jamon-bellota-100",
                Name = "Jamon de Bellota 100%",
                Category = "Ibericos",
                Tagline = "Curacion 48 meses",
                Description = "Pieza seleccionada por maestro cortador, equilibrio y persistencia.",
                ImageUrl = "https://images.unsplash.com/photo-1604977042946-1eecc30f269e?auto=format&fit=crop&w=1200&q=80",
                Price = new Money(120m),
                IsHighlighted = false
            }
        };

        foreach (var product in products)
        {
            Products.TryAdd(product.Id, product);
        }
    }
}
