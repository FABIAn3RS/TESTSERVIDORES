using Api.Application.Common.Data;
using Api.Application.Common.Messaging;
using Api.Application.Features.Users.Queries.GetUserById;
using Api.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace Api.Application.Features.Users.Queries.GetUsers;

public class GetUsersQueryHandler : IQueryHandler<GetUsersQuery, List<UserResponse>>
{
    private readonly IApplicationDbContext _context;

    public GetUsersQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<List<UserResponse>>> Handle(GetUsersQuery request, CancellationToken cancellationToken)
    {
        var users = await _context.Users
            .AsNoTracking()
            .Select(u => new UserResponse(
                u.Id,
                u.FirstName,
                u.LastName,
                u.Email.Value))
            .ToListAsync(cancellationToken);

        return users;
    }
}
