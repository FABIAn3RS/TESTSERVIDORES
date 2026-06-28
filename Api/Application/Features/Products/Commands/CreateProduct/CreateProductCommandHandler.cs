using Api.Application.Common.Data;
using Api.Application.Common.Messaging;
using Api.Domain.Common;
using Api.Domain.Entities;
using Api.Domain.ValueObjects;

namespace Api.Application.Features.Products.Commands.CreateProduct;

public class CreateProductCommandHandler : ICommandHandler<CreateProductCommand, Guid>
{
    private readonly IApplicationDbContext _context;

    public CreateProductCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<Guid>> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        // 1. Crear los objetos de valor de Vogen
        var priceAmountResult = MoneyAmount.TryCreate(request.PriceAmount);
        if (priceAmountResult.IsFailure)
        {
            return Result.Failure<Guid>(priceAmountResult.Error);
        }

        var priceCurrencyResult = Currency.TryCreate(request.Currency);
        if (priceCurrencyResult.IsFailure)
        {
            return Result.Failure<Guid>(priceCurrencyResult.Error);
        }

        var skuResult = Sku.TryCreate(request.Sku);
        if (skuResult.IsFailure)
        {
            return Result.Failure<Guid>(skuResult.Error);
        }

        // 2. Crear la entidad Product
        var productResult = Product.Create(
            request.Name,
            request.Description,
            priceAmountResult.Value,
            priceCurrencyResult.Value,
            skuResult.Value);

        if (productResult.IsFailure)
        {
            return Result.Failure<Guid>(productResult.Error);
        }

        var product = productResult.Value;

        // 3. Agregar y guardar cambios
        _context.Products.Add(product);
        await _context.SaveChangesAsync(cancellationToken);

        // 4. Retornar el ID del nuevo recurso
        return product.Id;
    }
}
