using Api.Application.Features.Users.Commands.CreateUser;
using Bogus;

namespace Api.Tests.Factories;

public static class UserTestDataFactory
{
    private static readonly Faker Faker = new("es");

    public static CreateUserCommand CreateValidCommand()
    {
        var firstName = Faker.Name.FirstName();
        var lastName = Faker.Name.LastName();
        var email = Faker.Internet.Email(firstName, lastName);
        return new CreateUserCommand(firstName, lastName, email);
    }

    public static CreateUserCommand CreateCommandWithEmail(string email)
    {
        var firstName = Faker.Name.FirstName();
        var lastName = Faker.Name.LastName();
        return new CreateUserCommand(firstName, lastName, email);
    }

    public static CreateUserCommand CreateCommandWithInvalidFirstName()
    {
        var lastName = Faker.Name.LastName();
        var email = Faker.Internet.Email(lastName);
        return new CreateUserCommand(string.Empty, lastName, email);
    }

    public static CreateUserCommand CreateCommandWithInvalidLastName()
    {
        var firstName = Faker.Name.FirstName();
        var email = Faker.Internet.Email(firstName);
        return new CreateUserCommand(firstName, string.Empty, email);
    }

    public static CreateUserCommand CreateCommandWithInvalidEmail()
    {
        var firstName = Faker.Name.FirstName();
        var lastName = Faker.Name.LastName();
        return new CreateUserCommand(firstName, lastName, "invalid-email-format");
    }
}
