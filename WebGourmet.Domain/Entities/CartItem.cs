using WebGourmet.Domain.Common;
using WebGourmet.Domain.ValueObjects;

namespace WebGourmet.Domain.Entities;

public sealed class CartItem
{
    public Guid ProductId { get; }
    public string Name { get; }
    public Money UnitPrice { get; }
    public int Quantity { get; private set; }

    public Money Total => UnitPrice * Quantity;

    public CartItem(Guid productId, string name, Money unitPrice, int quantity)
    {
        if (quantity <= 0)
        {
            throw new DomainException("Quantity must be greater than zero.");
        }

        ProductId = productId;
        Name = name;
        UnitPrice = unitPrice;
        Quantity = quantity;
    }

    public void ChangeQuantity(int quantity)
    {
        if (quantity <= 0)
        {
            throw new DomainException("Quantity must be greater than zero.");
        }

        Quantity = quantity;
    }

    public void Increment(int amount)
    {
        if (amount <= 0)
        {
            throw new DomainException("Amount must be greater than zero.");
        }

        Quantity += amount;
    }
}
