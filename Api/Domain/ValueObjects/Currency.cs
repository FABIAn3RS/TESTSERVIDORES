using Vogen;

namespace Api.Domain.ValueObjects;

[ValueObject<string>(conversions: Conversions.EfCoreValueConverter | Conversions.SystemTextJson)]
public readonly partial struct Currency
{
    private static Validation Validate(string value)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Length != 3)
        {
            return Validation.Invalid(
                "La moneda debe tener un formato de 3 caracteres ISO (ej. USD)."
            );
        }

        return Validation.Ok;
    }

    public static Api.Domain.Common.Result<Currency> TryCreate(string value)
    {
        try
        {
            return From(value.ToUpperInvariant());
        }
        catch (ValueObjectValidationException ex)
        {
            return Api.Domain.Common.Result.Failure<Currency>(
                new Api.Domain.Common.Error("Currency.Invalid", ex.Message)
            );
        }
    }
}
