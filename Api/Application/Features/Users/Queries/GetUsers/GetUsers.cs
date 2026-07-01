using Api.Application.Common.Messaging;
using Api.Application.Features.Users.Queries.GetUserById;
using Api.Domain.Common;
using Api.Infrastructure.Data;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api.Application.Features.Users.Queries.GetUsers
{
    public record GetUsersQuery(int PageNumber = 1, int PageSize = 10)
        : IQuery<PagedList<UserResponse>>;

    public record PagedList<T>(List<T> Items, int PageNumber, int PageSize, int TotalCount)
    {
        public bool HasNextPage => PageNumber * PageSize < TotalCount;
        public bool HasPreviousPage => PageNumber > 1;
    }

    public class GetUsersQueryValidator
    {
        public Result Validate(GetUsersQuery query)
        {
            if (query.PageNumber < 1)
            {
                return Result.Failure(
                    new Error(
                        "Users.PageNumberInvalid",
                        "El número de página debe ser mayor o igual a 1."
                    )
                );
            }

            if (query.PageSize < 1)
            {
                return Result.Failure(
                    new Error(
                        "Users.PageSizeInvalid",
                        "El tamaño de página debe ser mayor o igual a 1."
                    )
                );
            }

            if (query.PageSize > 100)
            {
                return Result.Failure(
                    new Error("Users.PageSizeExceeded", "El tamaño máximo de página es 100.")
                );
            }

            return Result.Success();
        }
    }

    public class GetUsersQueryHandler : IQueryHandler<GetUsersQuery, PagedList<UserResponse>>
    {
        private readonly AppDbContext _context;

        public GetUsersQueryHandler(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Result<PagedList<UserResponse>>> Handle(
            GetUsersQuery request,
            CancellationToken cancellationToken
        )
        {
            var validator = new GetUsersQueryValidator();
            var validationResult = validator.Validate(request);
            if (validationResult.IsFailure)
            {
                return Result.Failure<PagedList<UserResponse>>(validationResult.Error);
            }

            var totalCount = await _context.Users.CountAsync(cancellationToken);

            var users = await _context
                .Users.AsNoTracking()
                .OrderBy(u => u.LastName)
                .ThenBy(u => u.FirstName)
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(u => new UserResponse(u.Id, u.FirstName, u.LastName, u.Email.Value))
                .ToListAsync(cancellationToken);

            var pagedList = new PagedList<UserResponse>(
                users,
                request.PageNumber,
                request.PageSize,
                totalCount
            );

            return pagedList;
        }
    }
}

namespace Api.Controllers
{
    using Api.Application.Features.Users.Queries.GetUsers;

    public partial class UsersController
    {
        [HttpGet]
        public async Task<IActionResult> GetUsers(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            CancellationToken cancellationToken = default
        )
        {
            var query = new GetUsersQuery(pageNumber, pageSize);
            var result = await Sender.Send(query, cancellationToken);
            return HandleResult(result);
        }
    }
}
