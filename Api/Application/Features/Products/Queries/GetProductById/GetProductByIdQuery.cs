using Api.Application.Common.Messaging;

namespace Api.Application.Features.Products.Queries.GetProductById;

public record GetProductByIdQuery(Guid Id) : IQuery<ProductResponse>;
