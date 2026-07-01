using System.Net;
using System.Net.Http.Json;
using Api.Application.Features.Users.Commands.CreateUser;
using Api.Application.Features.Users.Queries.GetUserById;
using Api.Application.Features.Users.Queries.GetUsers;
using Api.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;

namespace Api.Tests.Features;

[TestFixture]
public class UsersTests : BaseIntegrationTest
{
    [Test]
    public async Task CreateUser_ShouldCreateUser_WhenCommandIsValid_ThroughMediator()
    {
        // Arrange
        var command = new CreateUserCommand("Juan", "Perez", "juan.perez@example.com");

        // Act
        var result = await Sender.Send(command);

        // Assert
        Assert.That(result.IsSuccess, Is.True);
        Assert.That(result.Value, Is.Not.EqualTo(Guid.Empty));

        // Verify in database
        using var scope = AssemblySetup.Factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var user = await db.Users.FirstOrDefaultAsync(u => u.Id == result.Value);
        
        Assert.That(user, Is.Not.Null);
        Assert.That(user.FirstName, Is.EqualTo("Juan"));
        Assert.That(user.LastName, Is.EqualTo("Perez"));
        Assert.That(user.Email.Value, Is.EqualTo("juan.perez@example.com"));
    }

    [Test]
    public async Task CreateUser_ShouldCreateUser_WhenRequestIsValid_ThroughMvcTesting()
    {
        // Arrange
        var command = new CreateUserCommand("Maria", "Gomez", "maria.gomez@example.com");

        // Act
        var response = await HttpClient.PostAsJsonAsync("/api/users", command);

        // Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created));
        
        var userId = await response.Content.ReadFromJsonAsync<Guid>();
        Assert.That(userId, Is.Not.EqualTo(Guid.Empty));

        // Verify database state
        using var scope = AssemblySetup.Factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var user = await db.Users.FirstOrDefaultAsync(u => u.Id == userId);
        
        Assert.That(user, Is.Not.Null);
        Assert.That(user.FirstName, Is.EqualTo("Maria"));
        Assert.That(user.LastName, Is.EqualTo("Gomez"));
        Assert.That(user.Email.Value, Is.EqualTo("maria.gomez@example.com"));
    }

    [Test]
    public async Task GetUserById_ShouldReturnUser_WhenUserExists_ThroughMediator()
    {
        // Arrange - Seed database first
        var command = new CreateUserCommand("Carlos", "Ruiz", "carlos.ruiz@example.com");
        var createResult = await Sender.Send(command);
        Assert.That(createResult.IsSuccess, Is.True);
        var userId = createResult.Value;

        // Act
        var query = new GetUserByIdQuery(userId);
        var queryResult = await Sender.Send(query);

        // Assert
        Assert.That(queryResult.IsSuccess, Is.True);
        Assert.That(queryResult.Value.Id, Is.EqualTo(userId));
        Assert.That(queryResult.Value.FirstName, Is.EqualTo("Carlos"));
        Assert.That(queryResult.Value.LastName, Is.EqualTo("Ruiz"));
        Assert.That(queryResult.Value.Email, Is.EqualTo("carlos.ruiz@example.com"));
    }

    [Test]
    public async Task GetUserById_ShouldReturnUser_WhenUserExists_ThroughMvcTesting()
    {
        // Arrange - Seed database first
        var command = new CreateUserCommand("Ana", "Silva", "ana.silva@example.com");
        var createResult = await Sender.Send(command);
        var userId = createResult.Value;

        // Act
        var response = await HttpClient.GetAsync($"/api/users/{userId}");

        // Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        
        var userResponse = await response.Content.ReadFromJsonAsync<UserResponse>();
        Assert.That(userResponse, Is.Not.Null);
        Assert.That(userResponse.Id, Is.EqualTo(userId));
        Assert.That(userResponse.FirstName, Is.EqualTo("Ana"));
        Assert.That(userResponse.LastName, Is.EqualTo("Silva"));
        Assert.That(userResponse.Email, Is.EqualTo("ana.silva@example.com"));
    }

    [Test]
    public async Task CreateUser_ShouldFail_WhenEmailAlreadyExists()
    {
        // Arrange - Create first user
        var command1 = new CreateUserCommand("Pedro", "Infante", "pedro@example.com");
        await Sender.Send(command1);

        // Act - Create second user with same email
        var command2 = new CreateUserCommand("Pedro", "Perez", "pedro@example.com");
        var result = await Sender.Send(command2);

        // Assert
        Assert.That(result.IsFailure, Is.True);
        Assert.That(result.Error.Code, Is.EqualTo("User.EmailAlreadyExists"));
    }
}
