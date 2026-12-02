using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text;
using Crowdfunding_Platform2.Models;
using Microsoft.IdentityModel.Tokens;
using MongoDB.Driver;
using Xunit;

namespace CrowdfundingPlatform.IntegrationTests;

public class IntegrationTestsCC : IClassFixture<MongoTestFixture>, IAsyncLifetime
{
    private readonly MongoTestFixture _mongoFixture;
    private readonly HttpClient _client;
    private readonly IMongoCollection<CampaignDocument> _campaignsCollection;

    public IntegrationTestsCC(MongoTestFixture mongoFixture)
    {
        _mongoFixture = mongoFixture;
        var factory = new CustomWebApplicationFactory(_mongoFixture);
        _client = factory.CreateClient();

        var db = _mongoFixture.Client.GetDatabase(_mongoFixture.DatabaseName);
        _campaignsCollection = db.GetCollection<CampaignDocument>("campaigns");
    }

    public async Task InitializeAsync()
    {
        await _mongoFixture.ResetDatabaseAsync();
    }

    public Task DisposeAsync() => Task.CompletedTask;

    private static string CreateTestJwtToken(string userId = "test-user-1", string role = "User")
    {
        var securityKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(CustomWebApplicationFactory.TestJwtSecretKey));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, userId),
            new(ClaimTypes.NameIdentifier, userId),
            new(ClaimTypes.Name, "integration_tester"),
            new(ClaimTypes.Role, role)
        };

        var token = new JwtSecurityToken(
            issuer: CustomWebApplicationFactory.TestJwtIssuer,
            audience: CustomWebApplicationFactory.TestJwtAudience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(30),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private async Task AuthorizeAsNewUserAsync(string password = "TestPassword123!")
    {
        var email = $"tester_{Guid.NewGuid():N}@example.com";

        var registerResponse = await _client.PostAsJsonAsync("/api/auth/register", new
        {
            Email = email,
            Password = password
        });
        registerResponse.EnsureSuccessStatusCode();

        var loginResponse = await _client.PostAsJsonAsync("/api/auth/login", new
        {
            Email = email,
            Password = password
        });
        loginResponse.EnsureSuccessStatusCode();

        var authData = await loginResponse.Content.ReadFromJsonAsync<AuthResponseDto>();
        Assert.NotNull(authData);
        Assert.False(string.IsNullOrWhiteSpace(authData.AccessToken));

        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", authData.AccessToken);
    }

    private void AuthorizeClient(string role = "User")
    {
        var token = CreateTestJwtToken(role: role);
        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);
    }

    [Fact]
    public async Task GetCampaigns_Returns200OK()
    {
        var response = await _client.GetAsync("/api/campaigns");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task CreateCampaign_ValidData_Returns201CreatedAndPersistsInMongo()
    {
        await AuthorizeAsNewUserAsync();

        var payload = new CreateCampaignDto
        {
            Title = "Інтеграційний збір",
            Description = "Опис для тесту",
            TargetAmount = 20000m,
            Deadline = DateTime.UtcNow.AddDays(30)
        };

        var response = await _client.PostAsJsonAsync("/api/campaigns", payload);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var rawBody = await response.Content.ReadAsStringAsync();
        var created = await response.Content.ReadFromJsonAsync<CampaignResponseDto>();
        Assert.True(created is not null, $"Не вдалося десеріалізувати CampaignResponseDto. Тіло відповіді: {rawBody}");
        Assert.Equal("Інтеграційний збір", created.Title);

        var savedInMongo = await _campaignsCollection
            .Find(c => c.Id == created.Id)
            .FirstOrDefaultAsync();

        Assert.NotNull(savedInMongo);
        Assert.Equal(20000m, savedInMongo.TargetAmount);
    }
}