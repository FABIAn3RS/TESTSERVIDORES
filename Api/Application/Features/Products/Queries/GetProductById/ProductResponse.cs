namespace Api.Application.Features.Products.Queries.GetProductById;

public record ProductResponse(
    Guid Id,
    string Name,
    string Description,
    decimal PriceAmount,
    string Currency,
    string Sku);
