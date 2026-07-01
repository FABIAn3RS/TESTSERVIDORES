using Api.Application.Common.Data;
using Api.Application.Common.Messaging;
using Api.Domain.Common;
using Api.Domain.Entities;
using Api.Domain.ValueObjects;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api.Application.Features.Users.Commands.CreateUser
{
    public record CreateUserCommand(string FirstName, string LastName, string Email)
        : ICommand<Guid>;

    public class CreateUserCommandValidator
    {
        public Result Validate(CreateUserCommand command)
        {
            if (string.IsNullOrWhiteSpace(command.FirstName))
            {
                return Result.Failure(
                    new Error("User.FirstNameRequired", "El nombre es obligatorio.")
                );
            }

            if (string.IsNullOrWhiteSpace(command.LastName))
            {
                return Result.Failure(
                    new Error("User.LastNameRequired", "El apellido es obligatorio.")
                );
            }

            var emailResult = Email.TryCreate(command.Email);
            if (emailResult.IsFailure)
            {
                return Result.Failure(emailResult.Error);
            }

            return Result.Success();
        }
    }

    public class CreateUserCommandHandler : ICommandHandler<CreateUserCommand, Guid>
    {
        private readonly IApplicationDbContext _context;

        public CreateUserCommandHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Result<Guid>> Handle(
            CreateUserCommand request,
            CancellationToken cancellationToken
        )
        {
            var validator = new CreateUserCommandValidator();
            var validationResult = validator.Validate(request);
            if (validationResult.IsFailure)
            {
                return Result.Failure<Guid>(validationResult.Error);
            }

            var emailResult = Email.TryCreate(request.Email);
            var emailExists = await _context.Users.AnyAsync(
                u => u.Email.Value == emailResult.Value.Value,
                cancellationToken
            );

            if (emailExists)
            {
                return Result.Failure<Guid>(
                    new Error(
                        "User.EmailAlreadyExists",
                        "El correo electrónico ya está registrado por otro usuario."
                    )
                );
            }

            var userResult = User.Create(request.FirstName, request.LastName, emailResult.Value);

            if (userResult.IsFailure)
            {
                return Result.Failure<Guid>(userResult.Error);
            }

            var user = userResult.Value;

            _context.Users.Add(user);
            await _context.SaveChangesAsync(cancellationToken);

            return user.Id;
        }
    }
}

namespace Api.Controllers
{
    using Api.Application.Features.Users.Commands.CreateUser;

    public partial class UsersController
    {
        [HttpPost]
        public async Task<IActionResult> CreateUser(
            [FromBody] CreateUserCommand command,
            CancellationToken cancellationToken
        )
        {
            var result = await Sender.Send(command, cancellationToken);

            if (result.IsFailure)
            {
                return HandleResult(result);
            }

            return CreatedAtAction(nameof(GetUserById), new { id = result.Value }, result.Value);
        }
    }
}
