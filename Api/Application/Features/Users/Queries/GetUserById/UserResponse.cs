namespace Api.Application.Features.Users.Queries.GetUserById;

public record UserResponse(
    Guid Id,
    string FirstName,
    string LastName,
    string Email);
