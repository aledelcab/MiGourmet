using WebGourmet.Domain.Common;
using WebGourmet.Domain.ValueObjects;

namespace WebGourmet.Domain.Entities;

public sealed class Cart
{
    private readonly List<CartItem> _items = [];

    public Guid Id { get; }
    public IReadOnlyCollection<CartItem> Items => _items.AsReadOnly();
    public Money Total => _items.Aggregate(Money.Zero(), (current, item) => current + item.Total);

    public Cart(Guid id)
    {
        Id = id;
    }

    public void AddItem(Product product, int quantity)
    {
        if (quantity <= 0)
        {
            throw new DomainException("Quantity must be greater than zero.");
        }

        var existing = _items.FirstOrDefault(x => x.ProductId == product.Id);
        if (existing is null)
        {
            _items.Add(new CartItem(product.Id, product.Name, product.Price, quantity));
            return;
        }

        existing.Increment(quantity);
    }

    public void UpdateItem(Guid productId, int quantity)
    {
        var item = _items.FirstOrDefault(x => x.ProductId == productId)
            ?? throw new DomainException("Item not found in cart.");

        item.ChangeQuantity(quantity);
    }

    public void RemoveItem(Guid productId)
    {
        var item = _items.FirstOrDefault(x => x.ProductId == productId);
        if (item is null)
        {
            return;
        }

        _items.Remove(item);
    }

    public void EnsureHasItems()
    {
        if (_items.Count == 0)
        {
            throw new DomainException("Cart is empty.");
        }
    }
}
