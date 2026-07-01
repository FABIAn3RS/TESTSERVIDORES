using Aspire.Hosting;
using Aspire.Hosting.Testing;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;
using Respawn;

namespace Api.Tests;

[SetUpFixture]
public class AssemblySetup
{
    private static DistributedApplication? _appHost;
    private static string? _connectionString;
    private static CustomWebApplicationFactory? _factory;

    public static string ConnectionString => _connectionString ?? throw new InvalidOperationException("AppHost not started.");
    public static CustomWebApplicationFactory Factory => _factory ?? throw new InvalidOperationException("WebApplicationFactory not started.");

    [OneTimeSetUp]
    public async Task RunBeforeAnyTests()
    {
        // 1. Build and start the test AppHost containing SQL Server
        var appHostTestingBuilder = await DistributedApplicationTestingBuilder.CreateAsync<Projects.Api_Tests_AppHost>();
        _appHost = await appHostTestingBuilder.BuildAsync();
        await _appHost.StartAsync();

        // 2. Wait for the database container to be healthy
        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(60));
        await _appHost.ResourceNotifications.WaitForResourceHealthyAsync("bdserver", cts.Token);

        // 3. Get the connection string for the database
        _connectionString = await _appHost.GetConnectionStringAsync("bd") ?? throw new InvalidOperationException("Could not retrieve connection string for resource 'bd'.");

        // 4. Create the WebApplicationFactory for the API
        _factory = new CustomWebApplicationFactory(_connectionString);

        // 5. Ensure the database schema is created
        using var scope = _factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<Api.Infrastructure.Data.AppDbContext>();
        await dbContext.Database.EnsureCreatedAsync();
    }

    [OneTimeTearDown]
    public async Task RunAfterAllTests()
    {
        if (_factory != null)
        {
            await _factory.DisposeAsync();
        }

        if (_appHost != null)
        {
            await _appHost.DisposeAsync();
        }
    }

    private static Respawner? _respawner;

    public static async Task ResetDatabaseAsync()
    {
        if (_respawner == null)
        {
            // Note: Since SQL Server might have constraint checking, we configure Respawner.
            _respawner = await Respawner.CreateAsync(ConnectionString, new RespawnerOptions
            {
                DbAdapter = DbAdapter.SqlServer,
                SchemasToInclude = new[] { "dbo" }
            });
        }

        await _respawner.ResetAsync(ConnectionString);
    }
}
