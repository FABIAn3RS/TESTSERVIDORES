using Vogen;

namespace Api.Domain.ValueObjects;

[ValueObject<string>(conversions: Conversions.EfCoreValueConverter | Conversions.SystemTextJson)]
public readonly partial struct Sku
{
    private static Validation Validate(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return Validation.Invalid("El SKU no puede estar vacío.");
        }

        return Validation.Ok;
    }

    public static Api.Domain.Common.Result<Sku> TryCreate(string value)
    {
        try
        {
            return From(value);
        }
        catch (ValueObjectValidationException ex)
        {
            return Api.Domain.Common.Result.Failure<Sku>(
                new Api.Domain.Common.Error("Sku.Invalid", ex.Message)
            );
        }
    }
}
