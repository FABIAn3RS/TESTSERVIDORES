using Api.Domain.Entities;
using Api.Domain.ValueObjects;
using Bogus;
using Microsoft.EntityFrameworkCore;

namespace Api.Infrastructure.Data;

public static class DbInitializer
{
    public static async Task SeedAsync(AppDbContext context)
    {
        // Crear base de datos si no existe (ideal para contenedores locales)
        await context.Database.EnsureCreatedAsync();

        // Sembrar Usuarios
        if (!await context.Users.AnyAsync())
        {
            var userFaker = new Faker<User>("es")
                .CustomInstantiator(f =>
                {
                    var firstName = f.Name.FirstName();
                    var lastName = f.Name.LastName();
                    var emailStr = f.Internet.Email(firstName, lastName);
                    var email = Email.From(emailStr);

                    return User.Create(firstName, lastName, email).Value;
                });

            var users = userFaker.Generate(15);
            context.Users.AddRange(users);
            await context.SaveChangesAsync();
        }

        // Sembrar Productos
        if (!await context.Products.AnyAsync())
        {
            var productFaker = new Faker<Product>("es")
                .CustomInstantiator(f =>
                {
                    var name = f.Commerce.ProductName();
                    var desc = f.Commerce.ProductDescription();
                    var priceVal = decimal.Parse(f.Commerce.Price(10, 1000));
                    var priceAmount = MoneyAmount.From(priceVal);
                    var currency = Currency.From("USD");
                    var sku = Sku.From(f.Commerce.Ean13());

                    return Product.Create(name, desc, priceAmount, currency, sku).Value;
                });

            var products = productFaker.Generate(15);
            context.Products.AddRange(products);
            await context.SaveChangesAsync();
        }
    }
}
