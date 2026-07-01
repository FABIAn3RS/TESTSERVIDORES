using System.Net;
using System.Net.Http.Json;
using Api.Application.Features.Products.Commands.CreateProduct;
using Api.Application.Features.Products.Queries.GetProductById;
using Api.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;

namespace Api.Tests.Features;

[TestFixture]
public class ProductsTests : BaseIntegrationTest
{
    [Test]
    public async Task CreateProduct_ShouldCreateProduct_WhenCommandIsValid_ThroughMediator()
    {
        // Arrange
        var command = new CreateProductCommand(
            "Laptop Gamer",
            "Laptop de alto rendimiento",
            1200.50m,
            "USD",
            "SKU-GAMER-123"
        );

        // Act
        var result = await Sender.Send(command);

        // Assert
        Assert.That(result.IsSuccess, Is.True);
        Assert.That(result.Value, Is.Not.EqualTo(Guid.Empty));

        // Verify in database
        using var scope = AssemblySetup.Factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var product = await db.Products.FirstOrDefaultAsync(p => p.Id == result.Value);
        
        Assert.That(product, Is.Not.Null);
        Assert.That(product.Name, Is.EqualTo("Laptop Gamer"));
        Assert.That(product.Description, Is.EqualTo("Laptop de alto rendimiento"));
        Assert.That(product.PriceAmount.Value, Is.EqualTo(1200.50m));
        Assert.That(product.PriceCurrency.Value, Is.EqualTo("USD"));
        Assert.That(product.Sku.Value, Is.EqualTo("SKU-GAMER-123"));
    }

    [Test]
    public async Task CreateProduct_ShouldCreateProduct_WhenRequestIsValid_ThroughMvcTesting()
    {
        // Arrange
        var command = new CreateProductCommand(
            "Teclado Mecánico",
            "Teclado switches red",
            85.00m,
            "USD",
            "SKU-KBD-RED-45"
        );

        // Act
        var response = await HttpClient.PostAsJsonAsync("/api/products", command);

        // Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created));
        
        var productId = await response.Content.ReadFromJsonAsync<Guid>();
        Assert.That(productId, Is.Not.EqualTo(Guid.Empty));

        // Verify in database
        using var scope = AssemblySetup.Factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var product = await db.Products.FirstOrDefaultAsync(p => p.Id == productId);
        
        Assert.That(product, Is.Not.Null);
        Assert.That(product.Name, Is.EqualTo("Teclado Mecánico"));
        Assert.That(product.PriceAmount.Value, Is.EqualTo(85.00m));
        Assert.That(product.Sku.Value, Is.EqualTo("SKU-KBD-RED-45"));
    }

    [Test]
    public async Task GetProductById_ShouldReturnProduct_WhenProductExists_ThroughMvcTesting()
    {
        // Arrange - Seed database first
        var command = new CreateProductCommand(
            "Monitor 4K",
            "Monitor IPS 32 pulgadas",
            450.00m,
            "USD",
            "SKU-MON-4K-99"
        );
        var createResult = await Sender.Send(command);
        var productId = createResult.Value;

        // Act
        var response = await HttpClient.GetAsync($"/api/products/{productId}");

        // Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        
        var productResponse = await response.Content.ReadFromJsonAsync<ProductResponse>();
        Assert.That(productResponse, Is.Not.Null);
        Assert.That(productResponse.Id, Is.EqualTo(productId));
        Assert.That(productResponse.Name, Is.EqualTo("Monitor 4K"));
        Assert.That(productResponse.Description, Is.EqualTo("Monitor IPS 32 pulgadas"));
        Assert.That(productResponse.PriceAmount, Is.EqualTo(450.00m));
        Assert.That(productResponse.Currency, Is.EqualTo("USD"));
        Assert.That(productResponse.Sku, Is.EqualTo("SKU-MON-4K-99"));
    }

    [Test]
    public async Task CreateProduct_ShouldFail_WhenNameIsEmpty()
    {
        // Arrange
        var command = new CreateProductCommand(
            "",
            "Sin nombre",
            10.00m,
            "USD",
            "SKU-NONE"
        );

        // Act
        var result = await Sender.Send(command);

        // Assert
        Assert.That(result.IsFailure, Is.True);
        Assert.That(result.Error.Code, Is.EqualTo("Product.NameRequired"));
    }
}
