using System.Net;
using System.Net.Http.Json;
using Api.Application.Features.Products.Commands.CreateProduct;
using Api.Application.Features.Products.Queries.GetProductById;
using Api.Infrastructure.Data;
using Api.Tests.Factories;
using Api.Tests.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;
using Shouldly;

namespace Api.Tests.Features;

[TestFixture]
public class ProductsTests : BaseIntegrationTest
{
    [Test]
    public async Task CreateProduct_ShouldCreateProduct_WhenCommandIsValid_ThroughMediator()
    {
        // Arrange
        var command = ProductTestDataFactory.CreateValidCommand();

        // Act
        var result = await Sender.Send(command);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.ShouldNotBe(Guid.Empty);

        // Verify in database
        using var scope = AssemblySetup.Factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var product = await db.Products.FirstOrDefaultAsync(p => p.Id == result.Value);
        
        product.ShouldNotBeNull();
        product.Name.ShouldBe(command.Name);
        product.Description.ShouldBe(command.Description);
        product.PriceAmount.Value.ShouldBe(command.PriceAmount);
        product.PriceCurrency.Value.ShouldBe(command.Currency);
        product.Sku.Value.ShouldBe(command.Sku);
    }

    [Test]
    public async Task CreateProduct_ShouldCreateProduct_WhenRequestIsValid_ThroughMvcTesting()
    {
        // Arrange
        var command = ProductTestDataFactory.CreateValidCommand();

        // Act
        var response = await HttpClient.PostAsJsonAsync("/api/products", command);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        
        var productId = await response.Content.ReadFromJsonAsync<Guid>();
        productId.ShouldNotBe(Guid.Empty);

        // Verify in database
        using var scope = AssemblySetup.Factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var product = await db.Products.FirstOrDefaultAsync(p => p.Id == productId);
        
        product.ShouldNotBeNull();
        product.Name.ShouldBe(command.Name);
        product.PriceAmount.Value.ShouldBe(command.PriceAmount);
        product.Sku.Value.ShouldBe(command.Sku);
    }

    [Test]
    public async Task GetProductById_ShouldReturnProduct_WhenProductExists_ThroughMvcTesting()
    {
        // Arrange - Seed database first
        var command = ProductTestDataFactory.CreateValidCommand();
        var createResult = await Sender.Send(command);
        var productId = createResult.Value;

        // Act
        var response = await HttpClient.GetAsync($"/api/products/{productId}");

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        
        var productResponse = await response.Content.ReadFromJsonAsync<ProductResponse>();
        productResponse.ShouldNotBeNull();
        productResponse.Id.ShouldBe(productId);
        productResponse.Name.ShouldBe(command.Name);
        productResponse.Description.ShouldBe(command.Description);
        productResponse.PriceAmount.ShouldBe(command.PriceAmount);
        productResponse.Currency.ShouldBe(command.Currency);
        productResponse.Sku.ShouldBe(command.Sku);
    }

    [Test]
    public async Task CreateProduct_ShouldFail_WhenNameIsEmpty()
    {
        // Arrange
        var command = ProductTestDataFactory.CreateCommandWithInvalidName();

        // Act
        var result = await Sender.Send(command);

        // Assert
        result.IsFailure.ShouldBeTrue();
        result.Error.Code.ShouldBe("Product.NameRequired");
    }

    [Test]
    public async Task CreateProduct_ShouldFail_WhenPriceIsNegative()
    {
        // Arrange
        var command = ProductTestDataFactory.CreateCommandWithInvalidPrice();

        // Act
        var result = await Sender.Send(command);

        // Assert
        result.IsFailure.ShouldBeTrue();
        result.Error.Code.ShouldBe("MoneyAmount.Invalid");
    }

    [Test]
    public async Task CreateProduct_ShouldFail_WhenCurrencyIsInvalid()
    {
        // Arrange
        var command = ProductTestDataFactory.CreateCommandWithInvalidCurrency();

        // Act
        var result = await Sender.Send(command);

        // Assert
        result.IsFailure.ShouldBeTrue();
        result.Error.Code.ShouldBe("Currency.Invalid");
    }

    [Test]
    public async Task CreateProduct_ShouldFail_WhenSkuIsEmpty()
    {
        // Arrange
        var command = ProductTestDataFactory.CreateCommandWithInvalidSku();

        // Act
        var result = await Sender.Send(command);

        // Assert
        result.IsFailure.ShouldBeTrue();
        result.Error.Code.ShouldBe("Sku.Invalid");
    }
}
