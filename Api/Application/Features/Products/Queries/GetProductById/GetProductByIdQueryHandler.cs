using Api.Application.Common.Data;
using Api.Application.Common.Messaging;
using Api.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace Api.Application.Features.Products.Queries.GetProductById;

public class GetProductByIdQueryHandler : IQueryHandler<GetProductByIdQuery, ProductResponse>
{
    private readonly IApplicationDbContext _context;

    public GetProductByIdQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<ProductResponse>> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        var product = await _context.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken);

        if (product == null)
        {
            return Result.Failure<ProductResponse>(new Error(
                "Product.NotFound",
                $"El producto con el ID {request.Id} no fue encontrado."));
        }

        var response = new ProductResponse(
            product.Id,
            product.Name,
            product.Description,
            product.PriceAmount.Value,
            product.PriceCurrency.Value,
            product.Sku.Value);

        return response;
    }
}
