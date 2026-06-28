using Api.Application.Common.Messaging;

namespace Api.Application.Features.Users.Commands.CreateUser;

public record CreateUserCommand(
    string FirstName,
    string LastName,
    string Email) : ICommand<Guid>;
