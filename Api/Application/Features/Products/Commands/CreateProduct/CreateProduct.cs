using Api.Application.Common.Data;
using Api.Application.Common.Messaging;
using Api.Domain.Common;
using Api.Domain.Entities;
using Api.Domain.ValueObjects;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Application.Features.Products.Commands.CreateProduct
{
    public record CreateProductCommand(
        string Name,
        string Description,
        decimal PriceAmount,
        string Currency,
        string Sku
    ) : ICommand<Guid>;

    public class CreateProductCommandValidator
    {
        public Result Validate(CreateProductCommand command)
        {
            if (string.IsNullOrWhiteSpace(command.Name))
            {
                return Result.Failure(
                    new Error("Product.NameRequired", "El nombre del producto es obligatorio.")
                );
            }

            var priceAmountResult = MoneyAmount.TryCreate(command.PriceAmount);
            if (priceAmountResult.IsFailure)
            {
                return Result.Failure(priceAmountResult.Error);
            }

            var priceCurrencyResult = Currency.TryCreate(command.Currency);
            if (priceCurrencyResult.IsFailure)
            {
                return Result.Failure(priceCurrencyResult.Error);
            }

            var skuResult = Sku.TryCreate(command.Sku);
            if (skuResult.IsFailure)
            {
                return Result.Failure(skuResult.Error);
            }

            return Result.Success();
        }
    }

    public class CreateProductCommandHandler : ICommandHandler<CreateProductCommand, Guid>
    {
        private readonly IApplicationDbContext _context;

        public CreateProductCommandHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Result<Guid>> Handle(
            CreateProductCommand request,
            CancellationToken cancellationToken
        )
        {
            var validator = new CreateProductCommandValidator();
            var validationResult = validator.Validate(request);
            if (validationResult.IsFailure)
            {
                return Result.Failure<Guid>(validationResult.Error);
            }

            var productResult = Product.Create(
                request.Name,
                request.Description,
                MoneyAmount.TryCreate(request.PriceAmount).Value,
                Currency.TryCreate(request.Currency).Value,
                Sku.TryCreate(request.Sku).Value
            );

            if (productResult.IsFailure)
            {
                return Result.Failure<Guid>(productResult.Error);
            }

            var product = productResult.Value;

            _context.Products.Add(product);
            await _context.SaveChangesAsync(cancellationToken);

            return product.Id;
        }
    }
}

namespace Api.Controllers
{
    using Api.Application.Features.Products.Commands.CreateProduct;

    public partial class ProductsController
    {
        [HttpPost]
        public async Task<IActionResult> CreateProduct(
            [FromBody] CreateProductCommand command,
            CancellationToken cancellationToken
        )
        {
            var result = await Sender.Send(command, cancellationToken);

            if (result.IsFailure)
            {
                return HandleResult(result);
            }

            return CreatedAtAction(nameof(GetProductById), new { id = result.Value }, result.Value);
        }
    }
}
