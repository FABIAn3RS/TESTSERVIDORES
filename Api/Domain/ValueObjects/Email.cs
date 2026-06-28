using System.Text.RegularExpressions;
using Api.Domain.Common;

namespace Api.Domain.ValueObjects;

public class Email : ValueObject
{
    private static readonly Regex EmailRegex = new(
        @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    public string Value { get; }

    private Email(string value)
    {
        Value = value;
    }

    public static Result<Email> Create(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return Result.Failure<Email>(new Error("Email.Empty", "El correo electrónico no puede estar vacío."));
        }

        if (!EmailRegex.IsMatch(email))
        {
            return Result.Failure<Email>(new Error("Email.InvalidFormat", "El formato del correo electrónico es inválido."));
        }

        return new Email(email.ToLowerInvariant().Trim());
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}
