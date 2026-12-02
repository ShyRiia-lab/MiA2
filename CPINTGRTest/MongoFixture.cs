using Crowdfunding_Platform2.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Mongo2Go;
using MongoDB.Driver;
using Xunit;

namespace CrowdfundingPlatform.IntegrationTests;

public class MongoTestFixture : IAsyncLifetime
{
    private MongoDbRunner? _runner;

    public IMongoClient Client { get; private set; } = null!;
    public string ConnectionString => _runner?.ConnectionString ?? "mongodb://localhost:27017";
    public string DatabaseName { get; } = $"CrowdfundingTestDb_{Guid.NewGuid():N}";

    public Task InitializeAsync()
    {
        _runner = MongoDbRunner.Start();
        Client = new MongoClient(_runner.ConnectionString);
        return Task.CompletedTask;
    }

    public async Task ResetDatabaseAsync()
    {
        if (Client != null)
        {
            await Client.DropDatabaseAsync(DatabaseName);
        }
    }

    public Task DisposeAsync()
    {
        _runner?.Dispose();
        return Task.CompletedTask;
    }
}

public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly MongoTestFixture _mongoFixture;

    public const string TestJwtSecretKey = "SuperSecretKeyForJwtTokenGeneration_AtLeast32Chars!";
    public const string TestJwtIssuer = "CrowdfundingPlatformApi";
    public const string TestJwtAudience = "CrowdfundingPlatformClient";

    public CustomWebApplicationFactory(MongoTestFixture mongoFixture)
    {
        _mongoFixture = mongoFixture;
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("JwtSettings:SecretKey", TestJwtSecretKey);
        builder.UseSetting("JwtSettings:Issuer", TestJwtIssuer);
        builder.UseSetting("JwtSettings:Audience", TestJwtAudience);
        builder.UseSetting("MongoDbSettings:ConnectionString", _mongoFixture.ConnectionString);
        builder.UseSetting("MongoDbSettings:DatabaseName", _mongoFixture.DatabaseName);

        builder.ConfigureAppConfiguration((_, configBuilder) =>
        {
            var testSettings = new Dictionary<string, string?>
            {
                ["JwtSettings:SecretKey"] = TestJwtSecretKey,
                ["JwtSettings:Issuer"] = TestJwtIssuer,
                ["JwtSettings:Audience"] = TestJwtAudience,
                ["MongoDbSettings:ConnectionString"] = _mongoFixture.ConnectionString,
                ["MongoDbSettings:DatabaseName"] = _mongoFixture.DatabaseName
            };

            configBuilder.AddInMemoryCollection(testSettings);
        });

        builder.ConfigureServices(services =>
        {
            var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(IMongoClient));
            if (descriptor != null)
                services.Remove(descriptor);

            services.AddSingleton<IMongoClient>(_mongoFixture.Client);

            services.Configure<MongoDbSettings>(opts =>
            {
                opts.ConnectionString = _mongoFixture.ConnectionString;
                opts.DatabaseName = _mongoFixture.DatabaseName;
            });
        });
    }
}