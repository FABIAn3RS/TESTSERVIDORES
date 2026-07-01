using Api.Application.Common.Data;
using Api.Application.Common.Messaging;
using Api.Application.Features.Users.Queries.GetUserById;
using Api.Domain.Common;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api.Application.Features.Users.Queries.GetUsers
{
    public record GetUsersQuery() : IQuery<List<UserResponse>>;

    public class GetUsersQueryValidator
    {
        public Result Validate(GetUsersQuery query)
        {
            return Result.Success();
        }
    }

    public class GetUsersQueryHandler : IQueryHandler<GetUsersQuery, List<UserResponse>>
    {
        private readonly IApplicationDbContext _context;

        public GetUsersQueryHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Result<List<UserResponse>>> Handle(
            GetUsersQuery request,
            CancellationToken cancellationToken
        )
        {
            var validator = new GetUsersQueryValidator();
            var validationResult = validator.Validate(request);
            if (validationResult.IsFailure)
            {
                return Result.Failure<List<UserResponse>>(validationResult.Error);
            }

            var users = await _context
                .Users.AsNoTracking()
                .Select(u => new UserResponse(u.Id, u.FirstName, u.LastName, u.Email.Value))
                .ToListAsync(cancellationToken);

            return users;
        }
    }
}

namespace Api.Controllers
{
    using Api.Application.Features.Users.Queries.GetUsers;

    public partial class UsersController
    {
        [HttpGet]
        public async Task<IActionResult> GetUsers(CancellationToken cancellationToken)
        {
            var query = new GetUsersQuery();
            var result = await Sender.Send(query, cancellationToken);
            return HandleResult(result);
        }
    }
}
