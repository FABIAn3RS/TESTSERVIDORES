using Api.Application.Common.Messaging;

namespace Api.Application.Features.Products.Commands.CreateProduct;

public record CreateProductCommand(
    string Name,
    string Description,
    decimal PriceAmount,
    string Currency,
    string Sku) : ICommand<Guid>;
