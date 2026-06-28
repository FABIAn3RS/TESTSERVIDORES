using Api.Domain.Common;

namespace Api.Domain.ValueObjects;

public class Price : ValueObject
{
    public decimal Amount { get; }
    public string Currency { get; }

    private Price(decimal amount, string currency)
    {
        Amount = amount;
        Currency = currency;
    }

    public static Result<Price> Create(decimal amount, string currency)
    {
        if (amount < 0)
        {
            return Result.Failure<Price>(new Error("Price.InvalidAmount", "El monto del precio no puede ser negativo."));
        }

        if (string.IsNullOrWhiteSpace(currency) || currency.Length != 3)
        {
            return Result.Failure<Price>(new Error("Price.InvalidCurrency", "La moneda debe tener un formato de 3 caracteres ISO (ej. USD)."));
        }

        return new Price(amount, currency.ToUpperInvariant());
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Amount;
        yield return Currency;
    }
}
