using Api.Application.Features.Products.Commands.CreateProduct;
using Bogus;

namespace Api.Tests.Factories;

public static class ProductTestDataFactory
{
    private static readonly Faker Faker = new("es");

    public static CreateProductCommand CreateValidCommand()
    {
        var name = Faker.Commerce.ProductName();
        var description = Faker.Commerce.ProductDescription();
        var price = decimal.Parse(Faker.Commerce.Price(5, 500));
        var sku = "SKU-" + Faker.Random.AlphaNumeric(8).ToUpper();
        return new CreateProductCommand(name, description, price, "USD", sku);
    }

    public static CreateProductCommand CreateCommandWithInvalidName()
    {
        var description = Faker.Commerce.ProductDescription();
        var price = decimal.Parse(Faker.Commerce.Price(5, 500));
        var sku = "SKU-" + Faker.Random.AlphaNumeric(8).ToUpper();
        return new CreateProductCommand(string.Empty, description, price, "USD", sku);
    }

    public static CreateProductCommand CreateCommandWithInvalidPrice()
    {
        var name = Faker.Commerce.ProductName();
        var description = Faker.Commerce.ProductDescription();
        var sku = "SKU-" + Faker.Random.AlphaNumeric(8).ToUpper();
        return new CreateProductCommand(name, description, -10.00m, "USD", sku);
    }

    public static CreateProductCommand CreateCommandWithInvalidCurrency()
    {
        var name = Faker.Commerce.ProductName();
        var description = Faker.Commerce.ProductDescription();
        var price = decimal.Parse(Faker.Commerce.Price(5, 500));
        var sku = "SKU-" + Faker.Random.AlphaNumeric(8).ToUpper();
        return new CreateProductCommand(name, description, price, "INVALID-CURRENCY", sku);
    }

    public static CreateProductCommand CreateCommandWithInvalidSku()
    {
        var name = Faker.Commerce.ProductName();
        var description = Faker.Commerce.ProductDescription();
        var price = decimal.Parse(Faker.Commerce.Price(5, 500));
        return new CreateProductCommand(name, description, price, "USD", string.Empty);
    }
}
