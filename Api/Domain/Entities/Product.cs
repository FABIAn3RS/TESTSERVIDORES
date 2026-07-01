using Api.Domain.Common;
using Api.Domain.ValueObjects;

namespace Api.Domain.Entities;

public class Product : Entity<Guid>
{
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public MoneyAmount PriceAmount { get; private set; }
    public Currency PriceCurrency { get; private set; }
    public Sku Sku { get; private set; }

    private Product(
        Guid id,
        string name,
        string description,
        MoneyAmount priceAmount,
        Currency priceCurrency,
        Sku sku
    )
        : base(id)
    {
        Name = name;
        Description = description;
        PriceAmount = priceAmount;
        PriceCurrency = priceCurrency;
        Sku = sku;
    }

    private Product() { } // Requerido por EF Core

    public static Result<Product> Create(
        string name,
        string description,
        MoneyAmount priceAmount,
        Currency priceCurrency,
        Sku sku
    )
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return Result.Failure<Product>(
                new Error("Product.NameRequired", "El nombre del producto es requerido.")
            );
        }

        return new Product(Guid.NewGuid(), name, description, priceAmount, priceCurrency, sku);
    }

    public void UpdateDetails(
        string name,
        string description,
        MoneyAmount priceAmount,
        Currency priceCurrency
    )
    {
        Name = name;
        Description = description;
        PriceAmount = priceAmount;
        PriceCurrency = priceCurrency;
    }
}
