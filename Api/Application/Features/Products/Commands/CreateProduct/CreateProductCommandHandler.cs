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
        // 1. Crear el objeto de valor Price (Valida internamente las reglas del negocio)
        var priceResult = Price.Create(request.PriceAmount, request.Currency);
        if (priceResult.IsFailure)
        {
            return Result.Failure<Guid>(priceResult.Error);
        }

        // 2. Crear la entidad Product (Valida internamente las reglas del negocio)
        var productResult = Product.Create(
            request.Name,
            request.Description,
            priceResult.Value,
            request.Sku);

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
