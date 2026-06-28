using Api.Application.Common.Messaging;
using Api.Application.Features.Users.Queries.GetUserById;

namespace Api.Application.Features.Users.Queries.GetUsers;

public record GetUsersQuery() : IQuery<List<UserResponse>>;
