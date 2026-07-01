using Api.Application.Common.Data;
using Api.Application.Common.Messaging;
using Api.Domain.Common;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api.Application.Features.Users.Queries.GetUserById
{
    public record GetUserByIdQuery(Guid Id) : IQuery<UserResponse>;

    public record UserResponse(Guid Id, string FirstName, string LastName, string Email);

    public class GetUserByIdQueryValidator
    {
        public Result Validate(GetUserByIdQuery query)
        {
            if (query.Id == Guid.Empty)
            {
                return Result.Failure(
                    new Error("User.IdInvalid", "El ID del usuario no es válido o está vacío.")
                );
            }

            return Result.Success();
        }
    }

    public class GetUserByIdQueryHandler : IQueryHandler<GetUserByIdQuery, UserResponse>
    {
        private readonly IApplicationDbContext _context;

        public GetUserByIdQueryHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Result<UserResponse>> Handle(
            GetUserByIdQuery request,
            CancellationToken cancellationToken
        )
        {
            var validator = new GetUserByIdQueryValidator();
            var validationResult = validator.Validate(request);
            if (validationResult.IsFailure)
            {
                return Result.Failure<UserResponse>(validationResult.Error);
            }

            var user = await _context
                .Users.AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == request.Id, cancellationToken);

            if (user == null)
            {
                return Result.Failure<UserResponse>(
                    new Error(
                        "User.NotFound",
                        $"El usuario con el ID {request.Id} no fue encontrado."
                    )
                );
            }

            var response = new UserResponse(
                user.Id,
                user.FirstName,
                user.LastName,
                user.Email.Value
            );

            return response;
        }
    }
}

namespace Api.Controllers
{
    using Api.Application.Features.Users.Queries.GetUserById;

    public partial class UsersController
    {
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetUserById(Guid id, CancellationToken cancellationToken)
        {
            var query = new GetUserByIdQuery(id);
            var result = await Sender.Send(query, cancellationToken);
            return HandleResult(result);
        }
    }
}
