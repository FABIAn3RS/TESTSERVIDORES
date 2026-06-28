using Api.Application.Common.Data;
using Api.Application.Common.Messaging;
using Api.Domain.Common;
using Api.Domain.Entities;
using Api.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace Api.Application.Features.Users.Commands.CreateUser;

public class CreateUserCommandHandler : ICommandHandler<CreateUserCommand, Guid>
{
    private readonly IApplicationDbContext _context;

    public CreateUserCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<Guid>> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        // 1. Crear el objeto de valor Email (Valida formato interno)
        var emailResult = Email.TryCreate(request.Email);
        if (emailResult.IsFailure)
        {
            return Result.Failure<Guid>(emailResult.Error);
        }

        // 2. Validar que el Email sea único en el sistema
        var emailExists = await _context.Users
            .AnyAsync(u => u.Email.Value == emailResult.Value.Value, cancellationToken);

        if (emailExists)
        {
            return Result.Failure<Guid>(new Error(
                "User.EmailAlreadyExists",
                "El correo electrónico ya está registrado por otro usuario."));
        }

        // 3. Crear la entidad User (Valida campos nombre/apellido)
        var userResult = User.Create(
            request.FirstName,
            request.LastName,
            emailResult.Value);

        if (userResult.IsFailure)
        {
            return Result.Failure<Guid>(userResult.Error);
        }

        var user = userResult.Value;

        // 4. Agregar y guardar cambios
        _context.Users.Add(user);
        await _context.SaveChangesAsync(cancellationToken);

        // 5. Retornar el ID del nuevo recurso
        return user.Id;
    }
}
