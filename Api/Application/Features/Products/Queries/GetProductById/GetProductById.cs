using Api.Application.Common.Data;
using Api.Application.Common.Messaging;
using Api.Domain.Common;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api.Application.Features.Products.Queries.GetProductById
{
    public record GetProductByIdQuery(Guid Id) : IQuery<ProductResponse>;

    public record ProductResponse(
        Guid Id,
        string Name,
        string Description,
        decimal PriceAmount,
        string Currency,
        string Sku
    );

    public class GetProductByIdQueryValidator
    {
        public Result Validate(GetProductByIdQuery query)
        {
            if (query.Id == Guid.Empty)
            {
                return Result.Failure(
                    new Error("Product.IdInvalid", "El ID del producto no es válido o está vacío.")
                );
            }

            return Result.Success();
        }
    }

    public class GetProductByIdQueryHandler : IQueryHandler<GetProductByIdQuery, ProductResponse>
    {
        private readonly IApplicationDbContext _context;

        public GetProductByIdQueryHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Result<ProductResponse>> Handle(
            GetProductByIdQuery request,
            CancellationToken cancellationToken
        )
        {
            var validator = new GetProductByIdQueryValidator();
            var validationResult = validator.Validate(request);
            if (validationResult.IsFailure)
            {
                return Result.Failure<ProductResponse>(validationResult.Error);
            }

            var product = await _context
                .Products.AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken);

            if (product == null)
            {
                return Result.Failure<ProductResponse>(
                    new Error(
                        "Product.NotFound",
                        $"El producto con el ID {request.Id} no fue encontrado."
                    )
                );
            }

            var response = new ProductResponse(
                product.Id,
                product.Name,
                product.Description,
                product.PriceAmount.Value,
                product.PriceCurrency.Value,
                product.Sku.Value
            );

            return response;
        }
    }
}

namespace Api.Controllers
{
    using Api.Application.Features.Products.Queries.GetProductById;

    public partial class ProductsController
    {
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetProductById(
            Guid id,
            CancellationToken cancellationToken
        )
        {
            var query = new GetProductByIdQuery(id);
            var result = await Sender.Send(query, cancellationToken);
            return HandleResult(result);
        }
    }
}
