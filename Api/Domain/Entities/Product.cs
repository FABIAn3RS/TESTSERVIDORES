using Api.Domain.Common;
using Api.Domain.ValueObjects;

namespace Api.Domain.Entities;

public class Product : Entity<Guid>
{
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public Price Price { get; private set; } = null!;
    public string Sku { get; private set; } = string.Empty;

    private Product(Guid id, string name, string description, Price price, string sku) : base(id)
    {
        Name = name;
        Description = description;
        Price = price;
        Sku = sku;
    }

    private Product() { } // Requerido por EF Core

    public static Result<Product> Create(string name, string description, Price price, string sku)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return Result.Failure<Product>(new Error("Product.NameRequired", "El nombre del producto es requerido."));
        }

        if (string.IsNullOrWhiteSpace(sku))
        {
            return Result.Failure<Product>(new Error("Product.SkuRequired", "El SKU del producto es requerido."));
        }

        return new Product(Guid.NewGuid(), name, description, price, sku);
    }

    public void UpdateDetails(string name, string description, Price price)
    {
        Name = name;
        Description = description;
        Price = price;
    }
}
