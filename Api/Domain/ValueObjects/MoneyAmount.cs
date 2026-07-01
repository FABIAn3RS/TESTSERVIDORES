using Vogen;

namespace Api.Domain.ValueObjects;

[ValueObject<decimal>(conversions: Conversions.EfCoreValueConverter | Conversions.SystemTextJson)]
public readonly partial struct MoneyAmount
{
    private static Validation Validate(decimal value)
    {
        if (value < 0)
        {
            return Validation.Invalid("El monto no puede ser negativo.");
        }

        return Validation.Ok;
    }

    public static Api.Domain.Common.Result<MoneyAmount> TryCreate(decimal value)
    {
        try
        {
            return From(value);
        }
        catch (ValueObjectValidationException ex)
        {
            return Api.Domain.Common.Result.Failure<MoneyAmount>(
                new Api.Domain.Common.Error("MoneyAmount.Invalid", ex.Message)
            );
        }
    }
}
