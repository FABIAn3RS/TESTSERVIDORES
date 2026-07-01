using System.Text.RegularExpressions;
using Vogen;

namespace Api.Domain.ValueObjects;

[ValueObject<string>(conversions: Conversions.EfCoreValueConverter | Conversions.SystemTextJson)]
public readonly partial struct Email
{
    private static readonly Regex EmailRegex = new(
        @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
        RegexOptions.Compiled | RegexOptions.IgnoreCase
    );

    private static Validation Validate(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return Validation.Invalid("El correo electrónico no puede estar vacío.");
        }

        if (!EmailRegex.IsMatch(value))
        {
            return Validation.Invalid("El formato del correo electrónico es inválido.");
        }

        return Validation.Ok;
    }

    public static Api.Domain.Common.Result<Email> TryCreate(string value)
    {
        try
        {
            return From(value);
        }
        catch (ValueObjectValidationException ex)
        {
            return Api.Domain.Common.Result.Failure<Email>(
                new Api.Domain.Common.Error("Email.InvalidFormat", ex.Message)
            );
        }
    }
}
