using Api.Domain.Common;
using Api.Domain.ValueObjects;

namespace Api.Domain.Entities;

public class User : Entity<Guid>
{
    public string FirstName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;
    public Email Email { get; private set; }

    private User(Guid id, string firstName, string lastName, Email email)
        : base(id)
    {
        FirstName = firstName;
        LastName = lastName;
        Email = email;
    }

    private User() { } // Requerido por EF Core

    public static Result<User> Create(string firstName, string lastName, Email email)
    {
        if (string.IsNullOrWhiteSpace(firstName))
        {
            return Result.Failure<User>(
                new Error("User.FirstNameRequired", "El nombre es requerido.")
            );
        }

        if (string.IsNullOrWhiteSpace(lastName))
        {
            return Result.Failure<User>(
                new Error("User.LastNameRequired", "El apellido es requerido.")
            );
        }

        return new User(Guid.NewGuid(), firstName, lastName, email);
    }

    public void UpdateDetails(string firstName, string lastName)
    {
        FirstName = firstName;
        LastName = lastName;
    }
}
