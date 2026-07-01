using Api.Tests;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;

namespace Api.Tests.Infrastructure;

[TestFixture]
public abstract class BaseIntegrationTest
{
    protected HttpClient HttpClient { get; private set; } = null!;
    protected IServiceScope TestScope { get; private set; } = null!;
    protected ISender Sender { get; private set; } = null!;

    [SetUp]
    public async Task Setup()
    {
        // Reset the database before each test to ensure a clean slate
        await AssemblySetup.ResetDatabaseAsync();

        // Create an HTTP client for MVC Testing
        HttpClient = AssemblySetup.Factory.CreateClient();

        // Create a service scope for executing Mediator requests directly
        TestScope = AssemblySetup.Factory.Services.CreateScope();
        Sender = TestScope.ServiceProvider.GetRequiredService<ISender>();
    }

    [TearDown]
    public void TearDown()
    {
        TestScope.Dispose();
        HttpClient.Dispose();
    }
}
