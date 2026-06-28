using Api.Application.Common.Data;
using Api.Application.Common.Messaging;
using Api.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace Api.Application.Features.Users.Queries.GetUserById;

public class GetUserByIdQueryHandler : IQueryHandler<GetUserByIdQuery, UserResponse>
{
    private readonly IApplicationDbContext _context;

    public GetUserByIdQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<UserResponse>> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
    {
        var user = await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == request.Id, cancellationToken);

        if (user == null)
        {
            return Result.Failure<UserResponse>(new Error(
                "User.NotFound",
                $"El usuario con el ID {request.Id} no fue encontrado."));
        }

        var response = new UserResponse(
            user.Id,
            user.FirstName,
            user.LastName,
            user.Email.Value);

        return response;
    }
}
