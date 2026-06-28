using Api.Application.Common.Messaging;

namespace Api.Application.Features.Users.Queries.GetUserById;

public record GetUserByIdQuery(Guid Id) : IQuery<UserResponse>;
