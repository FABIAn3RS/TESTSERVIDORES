using System.Net;
using System.Net.Http.Json;
using Api.Application.Features.Users.Commands.CreateUser;
using Api.Application.Features.Users.Queries.GetUserById;
using Api.Application.Features.Users.Queries.GetUsers;
using Api.Infrastructure.Data;
using Api.Tests.Factories;
using Api.Tests.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;
using Shouldly;

namespace Api.Tests.Features;

[TestFixture]
public class UsersTests : BaseIntegrationTest
{
    [Test]
    public async Task CreateUser_ShouldCreateUser_WhenCommandIsValid_ThroughMediator()
    {
        // Arrange
        var command = UserTestDataFactory.CreateValidCommand();

        // Act
        var result = await Sender.Send(command);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.ShouldNotBe(Guid.Empty);

        // Verify in database
        using var scope = AssemblySetup.Factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var user = await db.Users.FirstOrDefaultAsync(u => u.Id == result.Value);
        
        user.ShouldNotBeNull();
        user.FirstName.ShouldBe(command.FirstName);
        user.LastName.ShouldBe(command.LastName);
        user.Email.Value.ShouldBe(command.Email);
    }

    [Test]
    public async Task CreateUser_ShouldCreateUser_WhenRequestIsValid_ThroughMvcTesting()
    {
        // Arrange
        var command = UserTestDataFactory.CreateValidCommand();

        // Act
        var response = await HttpClient.PostAsJsonAsync("/api/users", command);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        
        var userId = await response.Content.ReadFromJsonAsync<Guid>();
        userId.ShouldNotBe(Guid.Empty);

        // Verify database state
        using var scope = AssemblySetup.Factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var user = await db.Users.FirstOrDefaultAsync(u => u.Id == userId);
        
        user.ShouldNotBeNull();
        user.FirstName.ShouldBe(command.FirstName);
        user.LastName.ShouldBe(command.LastName);
        user.Email.Value.ShouldBe(command.Email);
    }

    [Test]
    public async Task GetUserById_ShouldReturnUser_WhenUserExists_ThroughMediator()
    {
        // Arrange - Seed database first
        var command = UserTestDataFactory.CreateValidCommand();
        var createResult = await Sender.Send(command);
        createResult.IsSuccess.ShouldBeTrue();
        var userId = createResult.Value;

        // Act
        var query = new GetUserByIdQuery(userId);
        var queryResult = await Sender.Send(query);

        // Assert
        queryResult.IsSuccess.ShouldBeTrue();
        queryResult.Value.Id.ShouldBe(userId);
        queryResult.Value.FirstName.ShouldBe(command.FirstName);
        queryResult.Value.LastName.ShouldBe(command.LastName);
        queryResult.Value.Email.ShouldBe(command.Email);
    }

    [Test]
    public async Task GetUserById_ShouldReturnUser_WhenUserExists_ThroughMvcTesting()
    {
        // Arrange - Seed database first
        var command = UserTestDataFactory.CreateValidCommand();
        var createResult = await Sender.Send(command);
        var userId = createResult.Value;

        // Act
        var response = await HttpClient.GetAsync($"/api/users/{userId}");

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        
        var userResponse = await response.Content.ReadFromJsonAsync<UserResponse>();
        userResponse.ShouldNotBeNull();
        userResponse.Id.ShouldBe(userId);
        userResponse.FirstName.ShouldBe(command.FirstName);
        userResponse.LastName.ShouldBe(command.LastName);
        userResponse.Email.ShouldBe(command.Email);
    }

    [Test]
    public async Task CreateUser_ShouldFail_WhenEmailAlreadyExists()
    {
        // Arrange - Create first user
        var command1 = UserTestDataFactory.CreateValidCommand();
        await Sender.Send(command1);

        // Act - Create second user with same email
        var command2 = UserTestDataFactory.CreateCommandWithEmail(command1.Email);
        var result = await Sender.Send(command2);

        // Assert
        result.IsFailure.ShouldBeTrue();
        result.Error.Code.ShouldBe("User.EmailAlreadyExists");
    }

    [Test]
    public async Task CreateUser_ShouldFail_WhenFirstNameIsInvalid()
    {
        // Arrange
        var command = UserTestDataFactory.CreateCommandWithInvalidFirstName();

        // Act
        var result = await Sender.Send(command);

        // Assert
        result.IsFailure.ShouldBeTrue();
        result.Error.Code.ShouldBe("User.FirstNameRequired");
    }

    [Test]
    public async Task CreateUser_ShouldFail_WhenLastNameIsInvalid()
    {
        // Arrange
        var command = UserTestDataFactory.CreateCommandWithInvalidLastName();

        // Act
        var result = await Sender.Send(command);

        // Assert
        result.IsFailure.ShouldBeTrue();
        result.Error.Code.ShouldBe("User.LastNameRequired");
    }

    [Test]
    public async Task CreateUser_ShouldFail_WhenEmailIsInvalid()
    {
        // Arrange
        var command = UserTestDataFactory.CreateCommandWithInvalidEmail();

        // Act
        var result = await Sender.Send(command);

        // Assert
        result.IsFailure.ShouldBeTrue();
        result.Error.Code.ShouldBe("Email.InvalidFormat");
    }

    [Test]
    public async Task GetUserById_ShouldReturnFailure_WhenUserDoesNotExist_ThroughMediator()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();

        // Act
        var query = new GetUserByIdQuery(nonExistentId);
        var result = await Sender.Send(query);

        // Assert
        result.IsFailure.ShouldBeTrue();
        result.Error.Code.ShouldBe("User.NotFound");
    }

    [Test]
    public async Task GetUserById_ShouldReturnNotFound_WhenUserDoesNotExist_ThroughMvcTesting()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();

        // Act
        var response = await HttpClient.GetAsync($"/api/users/{nonExistentId}");

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }
}
